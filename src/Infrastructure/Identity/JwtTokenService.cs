using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Dtos.Configs;

namespace RequestApproval.Infrastructure.Identity;

internal sealed class JwtTokenService(
    JwtSettings settings)
    : IJwtTokenService
{
    public (string Token, DateTime ExpiresAtUtc) GenerateToken(
        string userId,
        string username,
        IEnumerable<string> roles)
    {
        var expiresAtUtc = DateTime.UtcNow.AddHours(2);

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                userId),

            new(
                ClaimTypes.Name,
                username)
        };

        claims.AddRange(
            roles.Select(role =>
                new Claim(
                    ClaimTypes.Role,
                    role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(settings.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAtUtc);
    }
}