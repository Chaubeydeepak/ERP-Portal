namespace WorkERP.Domain.Entities
{
    // The "outbox": mails waiting to be sent
    public class EmailMessage
    {
        public long Id { get; set; }
        public string ToEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string? Body { get; set; }                  // encrypted, removed after sending
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;
        public DateTime? SentAt { get; set; }
        public int Attempts { get; set; }
        public string? LastError { get; set; }
    }
}
