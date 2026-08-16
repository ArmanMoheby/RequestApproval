using RequestApproval.Domain.Base;
using RequestApproval.Domain.Enums;

public sealed class Request : BaseEntity<long>, ICreatable, IEditable, IRemovable
{
    private Request()
    {
    }

    private Request(
        string title,
        decimal amount,
        string? description,
        RequestAssignedRole assignedRole)
    {
        Title = title;
        Amount = amount;
        Description = description;
        AssignedRole = assignedRole;
        Status = RequestStatus.Pending;
    }

    public string Title { get; private set; } = null!;

    public decimal Amount { get; private set; }

    public string? Description { get; private set; }

    public RequestStatus Status { get; private set; }

    public RequestAssignedRole AssignedRole { get; private set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public bool IsRemoved { get; set; }

    public string? RemovedBy { get; set; }

    public DateTime? RemovedOn { get; set; }

    public static Request Create(
        string title,
        decimal amount,
        string? description,
        RequestAssignedRole assignedRole)
    {
        return new Request(
            title,
            amount,
            description,
            assignedRole);
    }

    public void Approve()
    {
        EnsurePending();
        Status = RequestStatus.Approved;
    }

    public void Reject()
    {
        EnsurePending();
        Status = RequestStatus.Rejected;
    }

    private void EnsurePending()
    {
        if (Status != RequestStatus.Pending)
            throw new InvalidOperationException(
                "Only pending requests can be approved or rejected.");
    }
}