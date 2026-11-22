namespace Pluginz.Management;

/// <summary>
/// Changes what is installed, enabled and configured. Reading is the job of <see cref="Registry.IPluginRegistry"/>.
/// </summary>
/// <remarks>
/// A plugin registers its services while the host starts, so a change takes effect after the next restart. Each
/// result carries the new <see cref="PluginInfo"/>, whose <see cref="PluginInfo.RestartRequired"/> says so.
/// </remarks>
public interface IPluginManager
{
    /// <summary>Runs the plugin's install code, then records it as installed and enabled.</summary>
    /// <param name="systemName">The system name. The lookup ignores case.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock, and is passed to <see cref="IPlugin.InstallAsync"/>.</param>
    /// <returns>
    /// The new snapshot. Not found when the plugin is not in the list. A conflict when it is already installed.
    /// Invalid when the manifest has problems or a dependency is missing, disabled, or out of range.
    /// An error when the install step throws. The plugin is left uninstalled in that case.
    /// </returns>
    Task<Result<PluginInfo>> InstallAsync(string systemName, CancellationToken cancellationToken = default);

    /// <summary>Runs the plugin's uninstall code, then records it as not installed. Its settings and data folder stay.</summary>
    /// <param name="systemName">The system name. The lookup ignores case.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock, and is passed to <see cref="IPlugin.UninstallAsync"/>.</param>
    /// <returns>
    /// The new snapshot. Not found when the plugin is not in the list. A conflict when it is not installed.
    /// Invalid when another installed plugin depends on it.
    /// An error when the plugin is loaded and its uninstall step throws. The plugin stays installed in that case.
    /// A plugin that cannot be loaded is still recorded as uninstalled.
    /// </returns>
    Task<Result<PluginInfo>> UninstallAsync(string systemName, CancellationToken cancellationToken = default);

    /// <summary>Turns an installed plugin on. It loads after the host restarts.</summary>
    /// <param name="systemName">The system name. The lookup ignores case.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock that serializes plugin changes.</param>
    /// <returns>
    /// The new snapshot. Not found when the plugin is not in the list. A conflict when it is not installed or is already enabled.
    /// Invalid when a dependency is missing, disabled, or out of range.
    /// </returns>
    Task<Result<PluginInfo>> EnableAsync(string systemName, CancellationToken cancellationToken = default);

    /// <summary>Turns an installed plugin off without uninstalling it. It stays loaded until the host restarts.</summary>
    /// <param name="systemName">The system name. The lookup ignores case.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock that serializes plugin changes.</param>
    /// <returns>
    /// The new snapshot. Not found when the plugin is not in the list. A conflict when it is not enabled.
    /// Invalid when another enabled plugin depends on it.
    /// </returns>
    Task<Result<PluginInfo>> DisableAsync(string systemName, CancellationToken cancellationToken = default);

    /// <summary>Saves the administrator's overrides: friendly name, display order, tenants and roles.</summary>
    /// <param name="form">The overrides. A value equal to the manifest stores no override. Blank tenant and role entries are dropped.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock that serializes plugin changes.</param>
    /// <returns>
    /// The new snapshot. Not found when the plugin is not in the list.
    /// Invalid when the friendly name is longer than 200 characters.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="form"/> is <see langword="null"/>.</exception>
    Task<Result<PluginInfo>> UpdateAsync(PluginForm form, CancellationToken cancellationToken = default);

    /// <summary>Deletes the files of a plugin that is not installed, and removes its saved state.</summary>
    /// <param name="systemName">The system name. The lookup ignores case.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock that serializes plugin changes.</param>
    /// <returns>
    /// Success when the folder is gone. Not found when the plugin is not in the list.
    /// A conflict when it is still installed, when another plugin depends on it, or when it is loaded from its own folder.
    /// An error when the files stay locked. A loaded plugin that was deleted leaves <see cref="Registry.IPluginRegistry.RestartRequired"/> set.
    /// </returns>
    Task<Result> DeleteAsync(string systemName, CancellationToken cancellationToken = default);

    /// <summary>Reads the plugins folder again and returns every plugin.</summary>
    /// <param name="cancellationToken">Cancels the wait for the lock that serializes plugin changes.</param>
    /// <returns>The plugins after the scan, ordered by display order and then friendly name.</returns>
    Task<Result<IReadOnlyList<PluginInfo>>> RescanAsync(CancellationToken cancellationToken = default);
}