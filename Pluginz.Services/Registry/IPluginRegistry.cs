namespace Pluginz.Registry;

/// <summary>What happened to a plugin.</summary>
public enum PluginChangeKind
{
    /// <summary>A plugin folder appeared, or its files changed.</summary>
    Discovered,

    /// <summary>The install step ran and the plugin was recorded as installed and enabled.</summary>
    Installed,

    /// <summary>The uninstall step finished, or was skipped because the plugin could not be loaded, and the plugin was recorded as not installed.</summary>
    Uninstalled,

    /// <summary>An installed plugin was turned on. It loads after the host restarts.</summary>
    Enabled,

    /// <summary>An installed plugin was turned off. It stays loaded until the host restarts.</summary>
    Disabled,

    /// <summary>The administrator changed the friendly name, order, tenants or roles.</summary>
    Updated,

    /// <summary>The plugin folder was deleted.</summary>
    Deleted,
}

/// <summary>The plugin that changed and what happened to it.</summary>
/// <param name="systemName">The plugin's system name.</param>
/// <param name="kind">What happened.</param>
public sealed class PluginChangedEventArgs(string systemName, PluginChangeKind kind) : EventArgs
{
    /// <summary>The plugin's system name.</summary>
    public string SystemName { get; } = systemName;

    /// <summary>What happened.</summary>
    public PluginChangeKind Kind { get; } = kind;
}

/// <summary>A read-only view of every plugin Pluginz knows about and of the ones that are loaded.</summary>
public interface IPluginRegistry
{
    /// <summary>Raised after any plugin is installed, removed, changed or discovered. It can fire on any thread.</summary>
    event EventHandler<PluginChangedEventArgs>? Changed;

    /// <summary>
    /// <see langword="true"/> when the host must restart for the current plugin state to take effect.
    /// It stays <see langword="true"/> after a loaded plugin is deleted, even though that plugin is no longer listed.
    /// </summary>
    bool RestartRequired { get; }

    /// <summary>All plugins ordered by display order, then friendly name.</summary>
    IReadOnlyList<PluginInfo> GetAll();

    /// <summary>Finds one plugin by system name.</summary>
    /// <param name="systemName">The system name. The comparison ignores case.</param>
    /// <returns>The snapshot, or <see langword="null"/> when no plugin has that name.</returns>
    PluginInfo? Find(string systemName);

    /// <summary>Finds the plugin that an assembly belongs to, including assemblies the plugin loads for itself.</summary>
    /// <param name="assembly">An assembly loaded into a plugin load context. A host assembly returns <see langword="null"/>.</param>
    /// <returns>The plugin that owns that load context, or <see langword="null"/>.</returns>
    PluginInfo? FindByAssembly(Assembly assembly);

    /// <summary>Finds the plugin whose load context contains <paramref name="type"/>.</summary>
    /// <param name="type">A type from a plugin assembly. A type from the host returns <see langword="null"/>.</param>
    /// <returns>The plugin, or <see langword="null"/> when the type's assembly was not loaded for a plugin.</returns>
    PluginInfo? FindByType(Type type) => FindByAssembly(type.Assembly);

    /// <summary>
    /// Whether the plugin's status is <see cref="PluginStatus.Active"/>.
    /// A plugin that is still loaded after it was disabled or uninstalled returns <see langword="false"/>.
    /// </summary>
    /// <param name="systemName">The system name. The comparison ignores case.</param>
    /// <returns><see langword="true"/> when that plugin is loaded and still installed and enabled.</returns>
    bool IsActive(string systemName);

    /// <summary>The main assemblies of the plugins that are loaded, in activation order.</summary>
    IReadOnlyList<Assembly> ActiveAssemblies { get; }

    /// <summary>The instances of the <see cref="IPlugin"/> types of the loaded plugins, in activation order.</summary>
    IReadOnlyList<IPlugin> ActivePlugins { get; }

    /// <summary>The concrete types in the loaded plugins' main assemblies that can be assigned to <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">The contract to match.</typeparam>
    /// <returns>Closed classes that are not abstract. A type that fails to load is skipped.</returns>
    IReadOnlyList<Type> GetTypes<T>();

    /// <summary>The concrete types in the loaded plugins' main assemblies that can be assigned to <paramref name="contract"/>.</summary>
    /// <param name="contract">The contract to match.</param>
    /// <returns>Closed classes that are not abstract. A type that fails to load is skipped.</returns>
    IReadOnlyList<Type> GetTypes(Type contract);

    /// <summary>
    /// Reads the plugins folder again. New folders appear and a changed version or a changed problem list is reported as discovered.
    /// A plugin that is loaded stays in the list when its folder has gone, until the host restarts.
    /// </summary>
    void Refresh();
}