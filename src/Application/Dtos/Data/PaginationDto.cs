namespace RequestApproval.Application.Dtos.Data;

public class PaginationDto(int pageIndex, int pageSize, int totalCount)
{
    public int PageSize { get; set; } = pageSize;
    public int PageIndex { get; } = pageIndex;
    public int TotalPages { get; } = (int)Math.Ceiling((double)totalCount / pageSize);
    public int TotalCount { get; } = totalCount;
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}