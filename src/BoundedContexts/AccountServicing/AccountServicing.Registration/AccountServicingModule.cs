using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AccountServicing.Registration;

/// <summary>
/// DI module for Account Servicing bounded context.
/// </summary>
public static class AccountServicingModule
{
    public static IServiceCollection AddAccountServicing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Domain services
        // services.AddScoped<IExpressionEngine, FleeExpressionEngine>();
        // services.AddScoped<IAmortizationSolver, BrentSolver>();

        // Application handlers
        // services.AddScoped<CreateAccountHandler>();

        // Infrastructure
        // services.AddScoped<IAccountRepository, MartenAccountRepository>();

        return services;
    }

    public static IEndpointRouteBuilder MapAccountServicingEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/account-servicing");

        // Endpoints will be added here
        group.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }))
            .WithName("AccountServicingHealth");

        return app;
    }

    public static IServiceCollection AddAccountServicingWorker(
        this IServiceCollection services)
    {
        // Message handlers
        // services.AddScoped<CreateAccountMessageHandler>();

        return services;
    }
}
