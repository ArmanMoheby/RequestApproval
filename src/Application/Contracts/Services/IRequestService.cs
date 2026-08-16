using RequestApproval.Application.Dtos.Request;

namespace RequestApproval.Application.Contracts.Services;

public interface IRequestService
{
    Task<long> CreateAsync(
        CreateRequestDto request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RequestDto>> GetAsync(
        CancellationToken cancellationToken);

    Task ApproveAsync(
        long id,
        CancellationToken cancellationToken);

    Task RejectAsync(
        long id,
        CancellationToken cancellationToken);
}