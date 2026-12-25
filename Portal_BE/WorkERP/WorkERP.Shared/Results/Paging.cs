namespace WorkERP.Shared.Results
{
    // Comes from the URL: ?page=2&pageSize=20
    public record PageQuery(int Page = 1, int PageSize = 20)
    {
        public const int MaxPageSize = 100;

        // Wrong values are corrected instead of rejected
        public int SafePage => Math.Clamp(Page, 1, 1_000_000);
        public int SafePageSize => Math.Clamp(PageSize, 1, MaxPageSize);
    }

    public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount);
}
