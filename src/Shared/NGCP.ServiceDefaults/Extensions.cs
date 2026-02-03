using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGCP.ServiceDefaults;

/// <summary>
/// Aspire service defaults extensions.
/// </summary>
public static class Extensions
{
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        // OpenTelemetry and health checks configuration will be added here
        return builder;
    }
}
