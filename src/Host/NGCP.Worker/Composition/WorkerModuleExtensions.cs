using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NGCP.Worker.Composition;

/// <summary>
/// Worker module composition extensions.
/// </summary>
public static class WorkerModuleExtensions
{
    public static IServiceCollection AddWorkerServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add worker-specific services (background service, message consumer, etc.)
        return services;
    }
}
