using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RequestApproval.Application.Contracts;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Contracts.Repositories;
using RequestApproval.Infrastructure.Identity;
using RequestApproval.Infrastructure.Identity.Seeders;
using RequestApproval.Infrastructure.Persistence;
using RequestApproval.Infrastructure.Persistence.Repositories;

namespace RequestApproval.Infrastructure;

public static class DependencyResolver
{
    public static void AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(connectionString, b =>
                b.EnableRetryOnFailure(5)));

        //services.AddDbContext<AppDbContext>(options =>
        //{
        //    options.UseNpgsql(
        //        connectionString,
        //        npgsqlOptions =>
        //        {
        //            npgsqlOptions.EnableRetryOnFailure(
        //                maxRetryCount: 5);
        //        });
        //});

        services.AddIdentityCore<ApplicationUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;

                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = false;
                })
                 .AddRoles<IdentityRole<Guid>>()
                 .AddEntityFrameworkStores<AppDbContext>();

        services.AddScoped<IAppDbContext, AppDbContext>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IdentitySeeder>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}