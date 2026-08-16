using Microsoft.AspNetCore.Mvc;
using Psm.Core.Response;
using Psm.Packages.FluentValidation.Extensions;
using RequestApproval.Api.Contracts;
using RequestApproval.Application.Contracts.Services;
using RequestApproval.Application.Dtos.Request;
using RequestApproval.Domain.Constants;

namespace RequestApproval.Api.Features;

public sealed class Request : IModule
{
    public IEndpointRouteBuilder RegisterEndpoints(
        IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/requests")
            .WithTags("Requests")
            .WithName("Requests")
            .MapToApiVersion(1)
            .RequireAuthorization();

        group.MapPost(
                "/",
                async (
                    [FromBody] CreateRequestDto request,
                    [FromServices] IRequestService service,
                    CancellationToken cancellationToken) =>
                {
                    var result = await service.CreateAsync(
                        request,
                        cancellationToken);

                    return ApiResponse<long>.Success(result);
                })
            .WithName("CreateRequest")
              .RequireAuthorization(policy => policy.RequireRole(RoleNames.Employee))
            .Produces<ApiResponse<long>>()
            .Produces<ApiResponse>(
                StatusCodes.Status400BadRequest)
            .Produces<ApiResponse>(
                StatusCodes.Status401Unauthorized)
            .AddFluentValidationFilters();

        group.MapGet(
                "/",
                async (
                    [FromServices] IRequestService service,
                    CancellationToken cancellationToken) =>
                {
                    var result = await service.GetAsync(
                        cancellationToken);

                    return ApiResponse<IReadOnlyList<RequestDto>>
                        .Success(result);
                })
            .WithName("GetRequests")
            .Produces<ApiResponse<IReadOnlyList<RequestDto>>>()
            .Produces<ApiResponse>(
                StatusCodes.Status401Unauthorized);

        group.MapPost(
                "/{id:long}/approve",
                async (
                    [FromRoute] long id,
                    [FromServices] IRequestService service,
                    CancellationToken cancellationToken) =>
                {
                    await service.ApproveAsync(
                        id,
                        cancellationToken);

                    return ApiResponse.Success();
                })
            .WithName("ApproveRequest")
            .Produces<ApiResponse>()
            .Produces<ApiResponse>(
                StatusCodes.Status401Unauthorized)
            .Produces<ApiResponse>(
                StatusCodes.Status403Forbidden)
            .Produces<ApiResponse>(
                StatusCodes.Status404NotFound);

        group.MapPost(
                "/{id:long}/reject",
                async (
                    [FromRoute] long id,
                    [FromServices] IRequestService service,
                    CancellationToken cancellationToken) =>
                {
                    await service.RejectAsync(
                        id,
                        cancellationToken);

                    return ApiResponse.Success();
                })
            .WithName("RejectRequest")
            .Produces<ApiResponse>()
            .Produces<ApiResponse>(
                StatusCodes.Status401Unauthorized)
            .Produces<ApiResponse>(
                StatusCodes.Status403Forbidden)
            .Produces<ApiResponse>(
                StatusCodes.Status404NotFound);

        return endpoints;
    }
}