namespace RequestApproval.Application.Contracts.Auth;

public interface ICurrentUserService
{
    string? UserId { get; }

    string? Username { get; }

    string UserIp { get; }

    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string role);
}