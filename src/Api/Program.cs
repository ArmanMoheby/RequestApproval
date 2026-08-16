using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Prometheus;
using RequestApproval.Api.Extensions;
using RequestApproval.Api.Middlewares;
using RequestApproval.Application;
using RequestApproval.Application.Dtos.Configs;
using RequestApproval.Infrastructure;
using RequestApproval.Infrastructure.Identity.Seeders;
using Serilog;
using System.Text;

try
{
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build())
        .Enrich.FromLogContext()
        .CreateLogger();

    Log.Information("Starting Request Approval API...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration
        .AddEnvironmentVariables();

    builder.Host.UseSerilog();

    builder.Logging.ClearProviders();

    builder.Logging.AddOpenTelemetry(options =>
    {
        options.IncludeFormattedMessage = true;
        options.IncludeScopes = true;
    });

    builder.Host.UseDefaultServiceProvider(options =>
    {
        options.ValidateScopes = true;
        options.ValidateOnBuild = true;
    });


    builder.Services.AddHttpLogging(options =>
    {
        options.LoggingFields = HttpLoggingFields.All;
        options.RequestBodyLogLimit = 4096;
        options.ResponseBodyLogLimit = 4096;
        options.CombineLogs = true;
    });


    var settings = builder.Configuration
        .Get<AppSettingsDto>()
        ?? throw new InvalidOperationException(
            "Application settings could not be loaded.");

    builder.Services
    .AddOptions<RequestApprovalOptions>()
    .Bind(builder.Configuration.GetSection(
        RequestApprovalOptions.SectionName))
    .Validate(
        x => x.ManagerApprovalThreshold > 0,
        "Manager approval threshold must be greater than zero.")
    .ValidateOnStart();

    builder.Services
        .AddOptions<AppSettingsDto>()
        .Bind(builder.Configuration)
        .ValidateOnStart();

    builder.Services.AddSingleton(settings.Jwt);

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddHttpClient();

    builder.Services.AddApplication();

    builder.Services.AddInfrastructure(
        settings.ConnectionString);

    builder.Services.AddApi(settings);

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });

    builder.Services
        .AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = settings.Jwt.Issuer,
                    ValidAudience = settings.Jwt.Audience,

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                                settings.Jwt.SecretKey)),

                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Console.WriteLine(
                        $"JWT ERROR: {context.Exception.Message}");

                    return Task.CompletedTask;
                },

                OnTokenValidated = context =>
                {
                    Console.WriteLine(
                        $"JWT VALIDATED: {context.Principal?.Identity?.Name}");

                    return Task.CompletedTask;
                }
            };
        });

    builder.Services.AddAuthorization();
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Request Approval API",
            Version = "v1"
        });

        options.AddSecurityDefinition(
            "Bearer",
            new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token."
            });

        options.AddSecurityRequirement(
            new OpenApiSecurityRequirement
            {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
            });
    });

    var app = builder.Build();
    app.UseCors("AllowAll");
    app.UseHttpsRedirection();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseHttpLogging();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Request Approval API v1");
    });
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider
            .GetRequiredService<IdentitySeeder>();

        await seeder.SeedAsync();
    }





    app.UseAuthentication();
    app.UseAuthorization();

    app.UseHttpMetrics();

    app.MapMetrics();

    app.RegisterEndpoints();


    Log.Information("Request Approval API started.");

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(
        ex,
        "Request Approval API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}