using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using WorkERP.Domain.Entities;
using WorkERP.Infrastructure.Data;

namespace WorkERP.Infrastructure.Email
{
    // Runs in the background and sends the waiting mails
    public class EmailSenderService : BackgroundService
    {
        private const int MaxAttempts = 5;
        private static readonly TimeSpan CheckEvery = TimeSpan.FromSeconds(10);

        private readonly IServiceScopeFactory _scopes;
        private readonly IDataProtector _protector;
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailSenderService> _logger;

        public EmailSenderService(IServiceScopeFactory scopes, IDataProtectionProvider protection,
            IOptions<EmailSettings> settings, ILogger<EmailSenderService> logger)
        {
            _scopes = scopes;
            _protector = protection.CreateProtector(AccountEmails.ProtectorPurpose);
            _settings = settings.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_settings.IsConfigured)
            {
                _logger.LogWarning("Email is not configured, mails stay in the outbox. Set Email:Password with dotnet user-secrets.");
                return;
            }

            using var timer = new PeriodicTimer(CheckEvery);

            do
            {
                try
                {
                    await SendWaitingAsync(stoppingToken);
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    // An error here must not stop the API
                    _logger.LogError(exception, "Could not process the email outbox.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task SendWaitingAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var waiting = await db.EmailMessages
                .Where(m => m.SentAt == null && m.Attempts < MaxAttempts && m.NextAttemptAt <= DateTime.UtcNow)
                .OrderBy(m => m.Id)
                .Take(10)
                .ToListAsync(cancellationToken);

            foreach (var message in waiting)
            {
                try
                {
                    await SendAsync(message, cancellationToken);
                    message.SentAt = DateTime.UtcNow;
                    message.Body = null;
                    message.LastError = null;
                    _logger.LogInformation("Email {Id} sent.", message.Id);
                }
                catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
                {
                    message.Attempts++;
                    message.NextAttemptAt = DateTime.UtcNow.AddMinutes(message.Attempts * 2);
                    message.LastError = exception.Message.Length > 500 ? exception.Message[..500] : exception.Message;
                    if (message.Attempts >= MaxAttempts) message.Body = null;    // do not keep a password forever
                    _logger.LogWarning("Email {Id} failed (attempt {Attempt}): {Error}", message.Id, message.Attempts, message.LastError);
                }

                // Saved after each mail, so a sent mail is not sent twice
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
            mail.To.Add(MailboxAddress.Parse(message.ToEmail));
            mail.Subject = message.Subject;
            mail.Body = new TextPart("plain") { Text = _protector.Unprotect(message.Body!) };

            using var client = new SmtpClient { Timeout = 30_000 };
            var security = _settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
            await client.ConnectAsync(_settings.Host, _settings.Port, security, cancellationToken);

            if (_settings.Password.Length > 0)
            {
                // Gmail shows app passwords with spaces
                await client.AuthenticateAsync(_settings.SenderEmail, _settings.Password.Replace(" ", ""), cancellationToken);
            }

            await client.SendAsync(new SmtpSendRequest(mail), cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
    }
}
