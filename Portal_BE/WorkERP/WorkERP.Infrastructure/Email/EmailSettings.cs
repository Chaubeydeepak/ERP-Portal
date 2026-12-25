namespace WorkERP.Infrastructure.Email
{
    // Filled from the "Email" section of the settings. Password comes from user secrets.
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool UseStartTls { get; set; } = true;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = "WorkERP";
        public string Password { get; set; } = string.Empty;
        public string LoginUrl { get; set; } = string.Empty;

        // A secured server needs a password
        public bool IsConfigured =>
            Host.Length > 0 && SenderEmail.Length > 0 && (Password.Length > 0 || !UseStartTls);
    }
}
