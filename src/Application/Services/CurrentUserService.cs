using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using RequestApproval.Application.Contracts.Auth;

namespace RequestApproval.Application.Services;

internal sealed class CurrentUserService(
    IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
{
    private ClaimsPrincipal User =>
        httpContextAccessor.HttpContext?.User
        ?? new ClaimsPrincipal();

    public string UserIp =>
        httpContextAccessor.HttpContext?
            .Connection
            .RemoteIpAddress?
            .MapToIPv4()
            .ToString()
        ?? "0.0.0.0";

    public string? Username =>
        User.FindFirstValue(ClaimTypes.Name);

    public string? UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    public IReadOnlyCollection<string> Roles =>
        User.FindAll(ClaimTypes.Role)
            .Select(x => x.Value)
            .ToArray();

    public bool IsInRole(string role) =>
        User.IsInRole(role);
}