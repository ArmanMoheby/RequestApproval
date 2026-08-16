using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Contracts.Services;
using RequestApproval.Application.Services;

namespace RequestApproval.Application;

public static class DependencyResolver
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddValidatorsFromAssembly(typeof(CurrentUserService).Assembly);
        services.AddScoped<IRequestService, RequestService>();
    }
}