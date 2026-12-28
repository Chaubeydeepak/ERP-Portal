namespace WorkERP.API.Authorization
{
    // The refresh token travels in a cookie that JavaScript cannot read
    public static class RefreshTokenCookie
    {
        public const string Name = "workerp_refresh";

        public static string? Read(HttpRequest request) => request.Cookies[Name];

        public static void Write(HttpResponse response, string token, DateTime expiresAt) =>
            response.Cookies.Append(Name, token, Options(expiresAt));

        public static void Delete(HttpResponse response) =>
            response.Cookies.Delete(Name, Options(null));

        private static CookieOptions Options(DateTime? expiresAt) => new()
        {
            HttpOnly = true,                    // not visible to JavaScript, so a script cannot steal it
            Secure = true,                      // only over https (browsers also allow localhost)
            SameSite = SameSiteMode.Strict,     // not sent with requests that other websites start
            Path = "/",                         // the browser sees /gw/..., not /api/...
            Expires = expiresAt
        };
    }
}
