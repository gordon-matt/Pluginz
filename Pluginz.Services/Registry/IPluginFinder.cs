namespace Pluginz.Registry;

/// <summary>
/// Asks which loaded plugins the current caller may use. <see cref="IPluginRegistry"/> lists everything. The finder
/// applies tenant and role restrictions, using <see cref="IPluginScope"/> unless you pass a <see cref="PluginAccess"/>.
/// </summary>
public interface IPluginFinder
{
    /// <summary>The plugins whose status is <see cref="PluginStatus.Active"/> and that the caller may use, optionally limited to one group.</summary>
    /// <param name="group">Only plugins in this group. <see langword="null"/> includes every group. The comparison ignores case.</param>
    /// <param name="access">The caller to test. <see langword="null"/> uses the current <see cref="IPluginScope"/>.</param>
    /// <returns>The matching plugins, ordered by display order and then friendly name.</returns>
    IReadOnlyList<PluginInfo> GetPlugins(string? group = null, PluginAccess? access = null);

    /// <summary>The loaded plugin instances that are assignable to <typeparamref name="T"/> and that the caller may use.</summary>
    /// <typeparam name="T">The instance type to return.</typeparam>
    /// <param name="access">The caller to test. <see langword="null"/> uses the current <see cref="IPluginScope"/>.</param>
    /// <returns>
    /// The matching instances, in activation order. A plugin that is still loaded after it was disabled is included
    /// when the caller may use it.
    /// </returns>
    IReadOnlyList<T> GetInstances<T>(PluginAccess? access = null)
        where T : class;

    /// <summary>Whether the plugin's status is <see cref="PluginStatus.Active"/> and the caller may use it.</summary>
    /// <param name="systemName">The system name. The comparison ignores case.</param>
    /// <param name="access">The caller to test. <see langword="null"/> uses the current <see cref="IPluginScope"/>.</param>
    /// <returns><see langword="false"/> when the plugin is missing, not active, or outside the caller's tenants or roles.</returns>
    bool IsAvailable(string systemName, PluginAccess? access = null);

    /// <summary>
    /// Whether the type comes from an active plugin that the caller may use. A type that is not from a plugin at all
    /// counts as available, so host code can use one check for both. Use it to gate behavior, for example in an
    /// event subscriber that a plugin ships.
    /// </summary>
    /// <param name="type">A type from the host or from a plugin assembly.</param>
    /// <param name="access">The caller to test. <see langword="null"/> uses the current <see cref="IPluginScope"/>.</param>
    /// <returns>
    /// <see langword="true"/> for a host type. For a plugin type, <see langword="true"/> when that plugin's status is
    /// <see cref="PluginStatus.Active"/> and the caller may use it.
    /// </returns>
    bool IsAvailable(Type type, PluginAccess? access = null);
}