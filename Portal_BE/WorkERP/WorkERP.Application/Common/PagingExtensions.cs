using Microsoft.EntityFrameworkCore;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Common
{
    public static class PagingExtensions
    {
        // The query must already be ordered. Only one page of rows is read from the database.
        public static async Task<PagedResult<T>> ToPagedAsync<T>(this IQueryable<T> query, PageQuery page, CancellationToken cancellationToken)
        {
            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page.SafePage - 1) * page.SafePageSize)
                .Take(page.SafePageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>(items, page.SafePage, page.SafePageSize, total);
        }
    }
}
