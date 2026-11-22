using Pluginz.Discovery;

namespace Pluginz.Management;

/// <summary>
/// Puts an unpacked plugin folder into the plugins folder. Archive upload and NuGet install both end here. The
/// plugin is discovered but not installed. Call <see cref="IPluginManager.InstallAsync"/> next.
/// </summary>
public interface IPluginFolderInstaller
{
    /// <summary>
    /// Validates the manifest in <paramref name="sourceDirectory"/>, then moves the folder into place. The source
    /// folder is consumed. When the plugin already exists, it is replaced. A plugin that is loaded from its own folder
    /// is staged instead and replaced at the next start.
    /// </summary>
    /// <param name="sourceDirectory">The unpacked plugin folder. It is moved, or copied when the move crosses a volume.</param>
    /// <param name="origin">Written to <c>.pluginz/origin.json</c> before the folder is moved.</param>
    /// <param name="cancellationToken">Cancels the wait for the lock that serializes plugin changes.</param>
    /// <returns>
    /// The discovered plugin. It is not installed. Invalid when the folder is not a usable plugin.
    /// Forbidden when <see cref="PluginzOptions.AllowedPrefixes"/> is set and the system name matches none of them.
    /// An error when the destination folder is in use. A failed replacement puts the previous folder back.
    /// </returns>
    Task<Result<PluginInfo>> InstallAsync(string sourceDirectory, PluginOriginRecord origin, CancellationToken cancellationToken = default);
}