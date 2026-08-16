namespace RequestApproval.Domain.Base;

public interface IRemovable
{
    bool IsRemoved { get; set; }

    string? RemovedBy { get; set; }

    DateTime? RemovedOn { get; set; }
}