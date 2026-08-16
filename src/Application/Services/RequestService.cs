using Microsoft.Extensions.Options;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Contracts.Repositories;
using RequestApproval.Application.Contracts.Services;
using RequestApproval.Application.Dtos.Configs;
using RequestApproval.Application.Dtos.Request;
using RequestApproval.Domain.Constants;
using RequestApproval.Domain.Enums;

namespace RequestApproval.Application.Services;

public sealed class RequestService(
    IRepository<Request> repository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IOptions<RequestApprovalOptions> options)
    : IRequestService
{
    private readonly RequestApprovalOptions _options = options.Value;

    public async Task<long> CreateAsync(
    CreateRequestDto request,
    CancellationToken cancellationToken)
    {
        var assignedRole =
            request.Amount <= _options.ManagerApprovalThreshold
                ? RequestAssignedRole.Manager
                : RequestAssignedRole.Finance;

        var entity = Request.Create(
            request.Title,
            request.Amount,
            request.Description,
            assignedRole);

        await repository.AddAsync(entity, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }

    public async Task<IReadOnlyList<RequestDto>> GetAsync(
     CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().ToString();

        var isManager = currentUser.IsInRole(RoleNames.Manager);
        var isFinance = currentUser.IsInRole(RoleNames.Finance);

        var requests = await repository.FindAsync(
            request =>
                request.CreatedBy == userId ||
                (isManager && request.AssignedRole == RequestAssignedRole.Manager) ||
                (isFinance && request.AssignedRole == RequestAssignedRole.Finance),
            cancellationToken);

        return [.. requests
            .OrderByDescending(x => x.CreatedOn)
            .Select(Map)];
    }

    public async Task ApproveAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var request = await GetAssignedRequestAsync(id, cancellationToken);

        request.Approve();

        repository.Update(request);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    public async Task RejectAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var request = await GetAssignedRequestAsync(
            id,
            cancellationToken);

        request.Reject();

        repository.Update(request);
        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    private async Task<Request> GetAssignedRequestAsync(
        long id,
        CancellationToken cancellationToken)
    {
        var request = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Request with id '{id}' was not found.");

        var allowedRole =
            request.AssignedRole switch
            {
                RequestAssignedRole.Manager => RoleNames.Manager,
                RequestAssignedRole.Finance => RoleNames.Finance,
                _ => throw new InvalidOperationException(
                    "Invalid assigned role.")
            };

        if (!currentUser.IsInRole(allowedRole))
            throw new UnauthorizedAccessException(
                "You are not allowed to approve or reject this request.");

        return request;
    }

    private Guid GetCurrentUserId()
    {
        if (!Guid.TryParse(currentUser.UserId, out var userId))
            throw new UnauthorizedAccessException("Authenticated user id is invalid.");
        return userId;
    }

    private static RequestDto Map(Request request)
    {
        return new RequestDto(
            request.Id,
            request.Title,
            request.Amount,
            request.Description,
            request.Status,
            request.AssignedRole,
            request.CreatedOn,
            request.CreatedBy);
    }
}