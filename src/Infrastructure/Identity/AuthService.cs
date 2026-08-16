using Microsoft.AspNetCore.Identity;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Dtos.Auth;
using RequestApproval.Domain.Constants;

namespace RequestApproval.Infrastructure.Identity;

internal sealed class AuthService(
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService)
    : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(
        RegisterDto request,
        CancellationToken cancellationToken = default)
    {
        var existingUser =
            await userManager.FindByNameAsync(request.Username);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "Username is already registered.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(errors);
        }

        await userManager.AddToRoleAsync(
            user,
            RoleNames.Employee);

        var roles = await userManager.GetRolesAsync(user);

        var (Token, ExpiresAtUtc) = jwtTokenService.GenerateToken(
            user.Id.ToString(),
            user.UserName!,
            roles);

        return new AuthResponseDto(
            Token,
            ExpiresAtUtc);
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginDto request,
        CancellationToken cancellationToken = default)
    {
        var user =
            await userManager.FindByNameAsync(request.Username) ?? throw new UnauthorizedAccessException(
                "Invalid username or password.");
        var validPassword =
            await userManager.CheckPasswordAsync(
                user,
                request.Password);

        if (!validPassword)
        {
            throw new UnauthorizedAccessException(
                "Invalid username or password.");
        }

        var roles = await userManager.GetRolesAsync(user);

        var (Token, ExpiresAtUtc) = jwtTokenService.GenerateToken(
            user.Id.ToString(),
            user.UserName!,
            roles);

        return new AuthResponseDto(
            Token,
            ExpiresAtUtc);
    }
}