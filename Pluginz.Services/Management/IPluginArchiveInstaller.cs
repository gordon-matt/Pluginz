namespace Pluginz.Management;

/// <summary>Installs a plugin from a zip file. NuGet packages are handled by the Pluginz.NuGet package.</summary>
public interface IPluginArchiveInstaller
{
    /// <summary>
    /// Unpacks the zip into a staging folder, checks every entry path, finds the plugin's manifest and hands the folder
    /// to <see cref="IPluginFolderInstaller"/>. The plugin is added but not installed.
    /// </summary>
    /// <param name="archive">The zip stream. It is left open.</param>
    /// <param name="fileName">Stored as the plugin's source. <see langword="null"/> stores no file name.</param>
    /// <param name="cancellationToken">Cancels reading the zip and the wait for the install lock.</param>
    /// <returns>
    /// The discovered plugin. Forbidden when <see cref="PluginzOptions.AllowUpload"/> is off.
    /// Invalid when the stream is not a zip, an entry path escapes the staging folder, the zip has more than 10,000 entries,
    /// the unpacked size is more than four times <see cref="PluginzOptions.MaxUploadMegabytes"/>, or no manifest is found.
    /// The manifest may sit in the zip root or in its single child folder.
    /// </returns>
    Task<Result<PluginInfo>> InstallAsync(Stream archive, string? fileName = null, CancellationToken cancellationToken = default);
}