namespace RequestApproval.Application.Dtos.Auth;
public sealed record RegisterDto(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName);