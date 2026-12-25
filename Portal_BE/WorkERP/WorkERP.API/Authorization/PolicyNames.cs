namespace WorkERP.API.Authorization
{
    public static class PolicyNames
    {
        // Logged in is enough, even with a temporary password
        public const string AllowTemporaryPassword = "AllowTemporaryPassword";
    }
}
