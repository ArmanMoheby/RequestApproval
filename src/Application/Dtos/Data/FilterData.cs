namespace RequestApproval.Application.Dtos.Data;

public sealed record FilterData(
    string? Filter,
    int? PageSize,
    int? PageIndex,
    string? Sort);