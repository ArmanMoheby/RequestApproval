using Asp.Versioning;
using RequestApproval.Api.Contracts;

namespace RequestApproval.Api.Extensions;

internal static class ModuleExtensions
{
    public static void RegisterEndpoints(this WebApplication app)
    {
        var apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1))
            .ReportApiVersions()
            .Build();
        var apiGroup = app.MapGroup("api/v{apiVersion:apiVersion}")
            .WithApiVersionSet(apiVersionSet);

        var modules = app.Services.GetServices<IModule>();
        foreach (var module in modules)
            module.RegisterEndpoints(apiGroup);
    }
}