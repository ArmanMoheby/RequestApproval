using System.Threading.RateLimiting;
using Asp.Versioning;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using RequestApproval.Api.Contracts;
using RequestApproval.Api.Middlewares;
using RequestApproval.Application.Common.Constants;
using RequestApproval.Application.Common.Extensions;
using RequestApproval.Application.Dtos.Configs;

namespace RequestApproval.Api.Extensions;

internal static class DependencyResolver
{
    public static void AddApi(this IServiceCollection services, AppSettingsDto settings)
    {
  
        services.AddRateLimiting();
        services.AddAllModules(typeof(Program));
        services.AddTransient<ExceptionHandlingMiddleware>();

        services.AddMemoryCache();
         services.AddEndpointsApiExplorer();
        services.AddApiVersioning(op =>
        {
            op.DefaultApiVersion = new ApiVersion(1);
            op.ReportApiVersions = true;
            op.ApiVersionReader = new UrlSegmentApiVersionReader();
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });
    }

    private static void AddRateLimiting(this IServiceCollection services)
    {
        //todo: read these configurations from appSettings 
        services.AddRateLimiter(limiterOptions =>
            {
                limiterOptions.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var userIdentifier = context.User.Identity?.GetUserId() ??
                                         context.Connection.RemoteIpAddress?.ToString() ?? "";
                    return RateLimitPartition.GetTokenBucketLimiter(userIdentifier,
                        _ => new TokenBucketRateLimiterOptions
                        {
                            TokenLimit = 100,
                            TokensPerPeriod = 10,
                            ReplenishmentPeriod = TimeSpan.FromSeconds(10)
                        });
                });
                limiterOptions.AddFixedWindowLimiter(RateLimitConstants.AddToCartEndpointRateLimitKey,
                    opt =>
                    {
                        opt.Window = TimeSpan.FromMinutes(1);
                        opt.PermitLimit = 30;
                    });
                limiterOptions.AddSlidingWindowLimiter(RateLimitConstants.LoginEndpointRateLimitKey,
                    opt =>
                    {
                        opt.Window = TimeSpan.FromMinutes(5);
                        opt.PermitLimit = 5;
                        opt.SegmentsPerWindow = 5;
                    });
                limiterOptions.AddTokenBucketLimiter(RateLimitConstants.UserSearchingRateLimitKey,
                    opt =>
                    {
                        opt.TokenLimit = 50;
                        opt.TokensPerPeriod = 5;
                        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(1);
                    });
                limiterOptions.AddConcurrencyLimiter(RateLimitConstants.PaymentEndpointRateLimitKey,
                    opt =>
                    {
                        opt.PermitLimit = 5;
                        opt.QueueLimit = 20;
                    });
            }
        );
    }

    private static void AddAllModules(this IServiceCollection services, params Type[] types)
    {
        // Using the `Scrutor` to add all the application's modules at once.
        services.Scan(scan =>
            scan.FromAssembliesOf(types)
                .AddClasses(classes => classes.AssignableTo<IModule>())
                .AsImplementedInterfaces()
                .WithSingletonLifetime());
    }

     

    public static WebApplication MapHealthCheckEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.UseHealthChecksUI(config => { config.UIPath = "/health-ui"; });
        return app;
    }
}