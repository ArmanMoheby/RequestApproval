using Microsoft.AspNetCore.Mvc;
using Psm.Core.Response;
using Psm.Packages.FluentValidation.Extensions;
using RequestApproval.Api.Contracts;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Dtos.Auth;

namespace RequestApproval.Api.Features
{
    public class AuthEndpoints : IModule
    {
        public IEndpointRouteBuilder RegisterEndpoints(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints
            .MapGroup("/auth")
            .WithTags("Authentication")
            .WithName("Authentication")
            .MapToApiVersion(1);

            group.MapPost(
                    "/register",
                    async (
                        [FromBody] RegisterDto request,
                        [FromServices] IAuthService service,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await service.RegisterAsync(
                            request,
                            cancellationToken);

                        return ApiResponse<AuthResponseDto>.Success(result);
                    })
                .WithName("Register")
                .Produces<ApiResponse<AuthResponseDto>>()
                .Produces<ApiResponse>(
                    StatusCodes.Status400BadRequest)
                .Produces<ApiResponse>(
                    StatusCodes.Status500InternalServerError)
                .AddFluentValidationFilters();

            group.MapPost(
                    "/login",
                    async (
                        [FromBody] LoginDto request,
                        [FromServices] IAuthService service,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await service.LoginAsync(  request,
                            cancellationToken);

                        return ApiResponse<AuthResponseDto>.Success(result);
                    })
                .WithName("Login")
                .Produces<ApiResponse<AuthResponseDto>>()
                .Produces<ApiResponse>(
                    StatusCodes.Status400BadRequest)
                .Produces<ApiResponse>(
                    StatusCodes.Status401Unauthorized)
                .Produces<ApiResponse>(
                    StatusCodes.Status500InternalServerError)
                .AddFluentValidationFilters();

            return group;
        }
    }
}
