
namespace RequestApproval.Application.Dtos.Auth;

public sealed record AuthResponseDto(
    string AccessToken,
    DateTime ExpiresAtUtc);

