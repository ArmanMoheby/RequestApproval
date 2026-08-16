namespace RequestApproval.Domain.Base;

public interface ICreatable
{
    string CreatedBy { get; set; }

    DateTime CreatedOn { get; set; }
}