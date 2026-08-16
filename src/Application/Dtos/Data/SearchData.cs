namespace RequestApproval.Application.Dtos.Data;

public sealed record SearchData(
    string? SearchText,
    int? PageSize,
    int? PageIndex,
    string? Sort
);