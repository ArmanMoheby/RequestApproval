namespace RequestApproval.Application.Dtos.Data;

public class PaginatedList<T>
{
    public PaginatedList(IEnumerable<T>? items, PaginationDto pagination)
    {
        Pagination = pagination;
        Items = items;
    }

    public PaginatedList()
    {
    }

    public IEnumerable<T>? Items { get; set; }
    public PaginationDto Pagination { get; set; } = null!;
}