using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using WorkERP.Application.Interfaces;
using WorkERP.Infrastructure.Data;
using WorkERP.Infrastructure.Email;
using WorkERP.Infrastructure.Identity;
using WorkERP.Shared.Constants;

namespace WorkERP.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

            // Asking for the interface gives the same context object of this request
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<ITokenService, TokenService>();
            services.AddJwtAuthentication(configuration);

            // Email: written to the outbox during a request, sent in the background
            services.Configure<EmailSettings>(configuration.GetSection("Email"));
            services.AddDataProtection().SetApplicationName("WorkERP");
            services.AddScoped<IAccountEmails, AccountEmails>();
            services.AddHostedService<EmailSenderService>();

            return services;
        }

        private static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var section = configuration.GetSection("Jwt");
            var settings = section.Get<JwtSettings>() ?? new JwtSettings();

            if (Encoding.UTF8.GetByteCount(settings.Key) < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Key is missing or shorter than 32 characters. " +
                    "Set it with: dotnet user-secrets set \"Jwt:Key\" \"<long random text>\" --project WorkERP.API");
            }

            services.Configure<JwtSettings>(section);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;    // keep claim names as written in the token
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = settings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = settings.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                        ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = ClaimNames.Name,
                        RoleClaimType = ClaimNames.Role
                    };
                });
        }
    }
}
