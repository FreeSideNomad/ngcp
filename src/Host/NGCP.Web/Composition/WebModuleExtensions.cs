using Microsoft.Extensions.DependencyInjection;

namespace NGCP.Web.Composition;

/// <summary>
/// Web module composition extensions.
/// </summary>
public static class WebModuleExtensions
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        // Add web-specific services (Razor Pages, etc.)
        return services;
    }
}
