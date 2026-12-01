using Heroicsoft.NetForge.Components;

namespace Pluginz.Components;

/// <summary>Registers the Pluginz admin pages and their menu link.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Blazor admin and its menu contributor. Call <c>AddPluginz</c> first. Add
        /// <c>AddPluginzNuGet</c> to get the NuGet browser, and add this assembly to
        /// <c>ForgeRouter.AdditionalAssemblies</c>.
        /// </summary>
        /// <returns>The same service collection.</returns>
        /// <remarks>
        /// NetForge components are registered only when <see cref="ToastService"/> is not already registered.
        /// <c>AddLocalizeLanguageSwitch</c> adds the language menu.
        /// Call <c>UsePluginzComponents</c> and <c>MapPluginzComponents</c> so that menu can change the culture.
        /// </remarks>
        /// <exception cref="InvalidOperationException"><c>AddPluginz</c> has not been called.</exception>
        public IServiceCollection AddPluginzComponents()
        {
            // Throws a clear message when AddPluginz has not run.
            services.GetPluginRegistry();

            if (!services.Any(descriptor => descriptor.ServiceType == typeof(ToastService)))
            {
                services.AddNetForgeComponents();
            }

            services.AddNetForgeMenuContributor<PluginzMenuContributor>();
            services.AddLocalizeLanguageSwitch();
            return services;
        }
    }
}