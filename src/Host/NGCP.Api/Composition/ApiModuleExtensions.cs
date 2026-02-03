using Microsoft.Extensions.DependencyInjection;

namespace NGCP.Api.Composition;

/// <summary>
/// API module composition extensions.
/// </summary>
public static class ApiModuleExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // Add API-specific services (validation, etc.)
        return services;
    }
}
