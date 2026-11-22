using Microsoft.Extensions.Configuration;
using Pluginz.Hosting;
using Pluginz.Packages;

namespace Pluginz;

/// <summary>Registers the NuGet search and install service.</summary>
public static class NuGetServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds <see cref="IPluginPackageService"/>, which installs plugins from NuGet packages. Call it after
        /// <c>AddPluginz</c>. Options bind from the <c>Pluginz:NuGet</c> configuration section when the host has one.
        /// </summary>
        /// <param name="configure">Changes the options after the configuration section is bound. <see langword="null"/> keeps the bound values.</param>
        /// <returns>The same service collection.</returns>
        /// <remarks>The package service needs the Pluginz runtime when it is first resolved.</remarks>
        public IServiceCollection AddPluginzNuGet(Action<PluginzNuGetOptions>? configure = null)
        {
            var builder = services.AddOptions<PluginzNuGetOptions>();
            // Binds from the configuration that AddPluginz was given, so this works whether or not the host registered IConfiguration yet.
            builder.Configure<PluginRuntime>((options, runtime) =>
                runtime.Configuration.GetSection(PluginzNuGetOptions.SectionName).Bind(options));

            if (configure is not null)
            {
                builder.Configure(configure);
            }

            services.AddSingleton<IPluginPackageService, PluginPackageService>();
            return services;
        }
    }
}