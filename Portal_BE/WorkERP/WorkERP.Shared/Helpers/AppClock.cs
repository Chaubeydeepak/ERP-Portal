namespace WorkERP.Shared.Helpers
{
    // "Today" depends on where you are. The server may run in UTC, so use the configured time zone.
    public class AppClock
    {
        private readonly TimeZoneInfo _timeZone;

        public AppClock(string timeZoneId)
        {
            _timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }

        public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _timeZone));
    }
}
