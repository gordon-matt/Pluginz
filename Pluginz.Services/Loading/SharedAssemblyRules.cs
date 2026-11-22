namespace Pluginz.Loading;

/// <summary>
/// Decides, for each assembly a plugin asks for, whether the plugin gets the host's copy or its own. This one
/// decision is what keeps type identity intact: a type that crosses the plugin boundary must come from one assembly.
/// </summary>
public sealed class SharedAssemblyRules
{
    private static readonly string[] pluginzAssemblies =
    [
        "Pluginz.Core", "Pluginz.Services", "Pluginz.Web", "Pluginz.NuGet", "Pluginz.Components",
    ];

    private readonly PluginIsolationOptions options;

    /// <summary>Creates the rules for one host.</summary>
    /// <param name="options">Which assemblies are shared. Pluginz assemblies are shared whatever this says.</param>
    /// <param name="catalog">The host's assemblies. <see langword="null"/> uses <see cref="HostAssemblyCatalog.Current"/>.</param>
    public SharedAssemblyRules(PluginIsolationOptions options, HostAssemblyCatalog? catalog = null)
    {
        this.options = options;
        Catalog = catalog ?? HostAssemblyCatalog.Current;
    }

    /// <summary>The host assemblies these rules consult.</summary>
    public HostAssemblyCatalog Catalog { get; }

    /// <summary>
    /// <see langword="true"/> when the plugin must use the host's copy of <paramref name="assemblyName"/>. The loader still falls back
    /// to the plugin's own copy when the host turns out not to have one.
    /// </summary>
    /// <param name="assemblyName">The simple assembly name. An empty name returns <see langword="false"/>.</param>
    /// <param name="privateAssemblies">
    /// Names the plugin loads from its own folder. <see langword="null"/> means there are none.
    /// Pluginz assemblies and framework assemblies are shared even when they are listed here.
    /// </param>
    /// <returns>Whether the loader should try the host's copy first.</returns>
    public bool IsShared(string assemblyName, IReadOnlyCollection<string>? privateAssemblies = null)
    {
        if (string.IsNullOrEmpty(assemblyName))
        {
            return false;
        }

        // Never separable. A second copy of these breaks the plugin contract or the runtime.
        return pluginzAssemblies.Contains(assemblyName, StringComparer.OrdinalIgnoreCase) || Catalog.IsFramework(assemblyName) || ((privateAssemblies?.Contains(assemblyName, StringComparer.OrdinalIgnoreCase)) != true && (options.SharedAssemblies.Contains(assemblyName, StringComparer.OrdinalIgnoreCase)
            || options.SharedPrefixes.Any(prefix => assemblyName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) || (options.Mode == PluginIsolationMode.PreferHost && Catalog.Provides(assemblyName))));
    }

    /// <summary>
    /// <see langword="true"/> when a package dependency does not need to be copied into the plugin folder because the plugin would
    /// load the host's copy anyway.
    /// </summary>
    /// <param name="assemblyName">The simple assembly name.</param>
    /// <param name="privateAssemblies">Names the plugin loads from its own folder. <see langword="null"/> means there are none.</param>
    /// <returns><see langword="true"/> when the assembly is shared and <see cref="Catalog"/> contains it.</returns>
    public bool IsProvidedByHost(string assemblyName, IReadOnlyCollection<string>? privateAssemblies = null) =>
        IsShared(assemblyName, privateAssemblies) && Catalog.Provides(assemblyName);
}