using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Pluginz.Hosting;
using Pluginz.Registry;
using Pluginz.Web;

namespace Pluginz;

/// <summary>Connects the active plugins to MVC, static files, middleware, endpoints, and Blazor.</summary>
public static class PluginWebExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Adds <see cref="IPluginWebAssemblies"/>. Call it after <c>AddPluginz</c>.</summary>
        /// <returns>The same service collection. A second call keeps the first registration.</returns>
        /// <exception cref="InvalidOperationException"><c>AddPluginz</c> has not been called.</exception>
        public IServiceCollection AddPluginzWeb()
        {
            services.GetPluginRegistry();
            services.TryAddSingleton<IPluginWebAssemblies, PluginWebAssemblies>();
            return services;
        }
    }

    extension(IMvcBuilder builder)
    {
        /// <summary>
        /// Makes the controllers, view components and compiled views of the active plugins part of the MVC
        /// application. Call it after <c>AddPluginz</c>, on the result of <c>AddControllers()</c> or similar.
        /// </summary>
        /// <returns>The same builder. A part whose name is already registered is skipped.</returns>
        /// <remarks>A related assembly, such as compiled Razor views, is loaded into the plugin's own load context.</remarks>
        /// <exception cref="InvalidOperationException"><c>AddPluginz</c> has not been called.</exception>
        public IMvcBuilder AddPluginzParts()
        {
            var registry = builder.Services.GetPluginRegistry();
            var parts = builder.PartManager.ApplicationParts;

            foreach (var assembly in registry.ActiveAssemblies)
            {
                foreach (var candidate in GetAssemblyWithRelated(assembly))
                {
                    foreach (var part in ApplicationPartFactory.GetApplicationPartFactory(candidate).GetApplicationParts(candidate))
                    {
                        if (!parts.Any(existing => existing.Name == part.Name))
                        {
                            parts.Add(part);
                        }
                    }
                }
            }

            return builder;
        }
    }

    extension(IApplicationBuilder app)
    {
        /// <summary>
        /// Serves each active plugin's <c>wwwroot</c> and lets <see cref="IWebPlugin"/> plugins add middleware. Call it after
        /// <c>UseStaticFiles()</c> and before <c>UseRouting()</c>.
        /// </summary>
        /// <returns>The same application builder.</returns>
        /// <remarks>
        /// Files are served at <c>/_content/{AssemblyName}</c>, the same address a Razor class library uses, and at
        /// <c>/plugins/{SystemName}</c>. When the assembly name and the system name differ, they are also served at
        /// <c>/_content/{SystemName}</c>. A plugin with no <c>wwwroot</c> still gets to add middleware.
        /// </remarks>
        /// <exception cref="InvalidOperationException">Pluginz is not registered on the host.</exception>
        public IApplicationBuilder UsePluginz()
        {
            var runtime = app.ApplicationServices.GetRequiredService<PluginRuntime>();
            var logger = app.ApplicationServices.GetRequiredService<ILoggerFactory>().CreateLogger("Pluginz");

            foreach (var entry in runtime.RegistryInternal.ActiveEntries)
            {
                string? wwwroot = entry.LoadedDirectory is null ? null : Path.Combine(entry.LoadedDirectory, "wwwroot");
                if (wwwroot is not null && Directory.Exists(wwwroot))
                {
                    string assemblyName = entry.Assembly!.GetName().Name!;
                    var provider = new PhysicalFileProvider(wwwroot);

                    app.UseStaticFiles(new StaticFileOptions { FileProvider = provider, RequestPath = $"/_content/{assemblyName}" });

                    if (!string.Equals(assemblyName, entry.SystemName, StringComparison.OrdinalIgnoreCase))
                    {
                        app.UseStaticFiles(new StaticFileOptions { FileProvider = provider, RequestPath = $"/_content/{entry.SystemName}" });
                    }

                    app.UseStaticFiles(new StaticFileOptions { FileProvider = provider, RequestPath = $"/plugins/{entry.SystemName}" });
                    logger.LogDebug("Serving static files of plugin {SystemName} from {Path}", entry.SystemName, wwwroot);
                }

                if (entry is { Instance: IWebPlugin web, Context: not null })
                {
                    web.Configure(app, new PluginRuntimeContext(entry.Context, app.ApplicationServices));
                }
            }

            return app;
        }
    }

    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>Calls <see cref="IWebPlugin.MapEndpoints"/> on every active web plugin, in activation order.</summary>
        /// <returns>The same route builder. A plugin that is not an <see cref="IWebPlugin"/> is skipped.</returns>
        /// <exception cref="InvalidOperationException">Pluginz is not registered on the host.</exception>
        public IEndpointRouteBuilder MapPluginz()
        {
            var runtime = endpoints.ServiceProvider.GetRequiredService<PluginRuntime>();

            foreach (var entry in runtime.RegistryInternal.ActiveEntries)
            {
                if (entry is { Instance: IWebPlugin web, Context: not null })
                {
                    web.MapEndpoints(endpoints, new PluginRuntimeContext(entry.Context, endpoints.ServiceProvider));
                }
            }

            return endpoints;
        }
    }

    extension(RazorComponentsEndpointConventionBuilder builder)
    {
        /// <summary>
        /// Adds the active plugins' assemblies to <c>MapRazorComponents</c>, so that their <c>@page</c> components get
        /// endpoints. The router needs the same assemblies. See <see cref="IPluginWebAssemblies"/>.
        /// </summary>
        /// <param name="services">The host services. They must contain <see cref="IPluginRegistry"/>.</param>
        /// <returns>The same builder. It is unchanged when no plugin is loaded.</returns>
        /// <exception cref="InvalidOperationException"><paramref name="services"/> has no plugin registry.</exception>
        public RazorComponentsEndpointConventionBuilder AddPluginzAssemblies(IServiceProvider services)
        {
            var assemblies = services.GetRequiredService<IPluginRegistry>().ActiveAssemblies;
            return assemblies.Count == 0 ? builder : builder.AddAdditionalAssemblies([.. assemblies]);
        }
    }

    private static IEnumerable<Assembly> GetAssemblyWithRelated(Assembly assembly)
    {
        yield return assembly;

        // Compiled Razor views live in a separate assembly that the main one points to. The framework would load it
        // into the default context, so load it into the plugin's own context instead.
        var context = AssemblyLoadContext.GetLoadContext(assembly);
        string? directory = Path.GetDirectoryName(assembly.Location);
        if (context is null || directory is null)
        {
            yield break;
        }

        foreach (var related in assembly.GetCustomAttributes<RelatedAssemblyAttribute>())
        {
            string path = Path.Combine(directory, $"{related.AssemblyFileName}.dll");
            if (File.Exists(path))
            {
                yield return context.LoadFromAssemblyPath(path);
            }
        }
    }
}