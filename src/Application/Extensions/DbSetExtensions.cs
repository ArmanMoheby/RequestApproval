using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using RequestApproval.Application.Dtos.Data;

namespace RequestApproval.Application.Extensions;

public static class DbSetExtensions
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 50000000;

    public static IQueryable<T> Filter<T>(this IQueryable<T> query, string? filter)
    {
        return string.IsNullOrEmpty(filter) ? query : query.Where(filter);
    }

    public static async Task<PaginatedList<T>> PaginationAsync<T>(this IQueryable<T> query, int? pageSize,
        int? pageIndex)
    {
        pageSize = pageSize switch
        {
            null => DefaultPageSize,
            > MaxPageSize => MaxPageSize,
            _ => pageSize
        };
        pageIndex ??= 1;
        var countAll = await query.CountAsync();
        var items = await query
            .Skip((pageIndex.Value - 1) * pageSize!.Value)
            .Take(pageSize.Value)
            .ToListAsync();

        var pagedList = new PaginatedList<T>(items, new PaginationDto(pageIndex.Value, pageSize.Value, countAll));
        return pagedList;
    }

    public static IQueryable<T> Sort<T>(this IQueryable<T> query, string? sort)
    {
        return string.IsNullOrEmpty(sort) ? query : query.OrderBy(sort);
    }


    public static async Task<PaginatedList<T>> SortAndPaginationAsync<T>(this IQueryable<T> query, string? sort,
        int? pageSize, int? pageIndex)
    {
        query = string.IsNullOrEmpty(sort) ? query : query.OrderBy(sort);
        pageSize = pageSize switch
        {
            null => DefaultPageSize,
            > MaxPageSize => MaxPageSize,
            _ => pageSize
        };
        pageIndex ??= 1;
        var countAll = await query.CountAsync();
        var items = await query
            .Skip((pageIndex.Value - 1) * pageSize!.Value)
            .Take(pageSize.Value)
            .ToListAsync();

        var pagedList = new PaginatedList<T>(items, new PaginationDto(pageIndex.Value, pageSize.Value, countAll));
        return pagedList;
    }
}