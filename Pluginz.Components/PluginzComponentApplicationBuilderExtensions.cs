using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Pluginz.Components;

/// <summary>Connects the admin pages to the request culture.</summary>
public static class PluginzComponentApplicationBuilderExtensions
{
    extension(IApplicationBuilder app)
    {
        /// <summary>
        /// Selects the request culture from the Localize cookie, then from the browser's Accept-Language header.
        /// Call it once, before the endpoints run. A second call is ignored.
        /// </summary>
        /// <returns>The same application builder.</returns>
        public IApplicationBuilder UsePluginzComponents()
        {
            app.UseLocalize();
            return app;
        }
    }

    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>Maps the culture switch used by the language menu. A second call is ignored.</summary>
        /// <returns>The same route builder.</returns>
        public IEndpointRouteBuilder MapPluginzComponents()
        {
            endpoints.MapLocalizeCulture();
            return endpoints;
        }
    }
}