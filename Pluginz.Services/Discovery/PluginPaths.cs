namespace Pluginz.Discovery;

/// <summary>Every folder and file that Pluginz uses, resolved to absolute paths once.</summary>
public sealed class PluginPaths
{
    private PluginPaths(string contentRoot, string pluginsRoot, string dataRoot)
    {
        ContentRoot = contentRoot;
        PluginsRoot = pluginsRoot;
        DataRoot = dataRoot;
    }

    /// <summary>The host's content root, which relative paths in settings are resolved against.</summary>
    public string ContentRoot { get; }

    /// <summary>One sub-folder per plugin.</summary>
    public string PluginsRoot { get; }

    /// <summary>The root for everything Pluginz writes besides the plugins themselves.</summary>
    public string DataRoot { get; }

    /// <summary>The JSON file that records install, enable, and administrator overrides. It lives in <see cref="DataRoot"/> as <c>plugins.json</c>.</summary>
    public string StateFile => Path.Combine(DataRoot, "plugins.json");

    /// <summary>Copies that plugins are loaded from when shadow copy is on. It lives in <see cref="DataRoot"/> as <c>shadow</c>.</summary>
    public string ShadowRoot => Path.Combine(DataRoot, "shadow");

    /// <summary>Updates that wait for the next start because the plugin is loaded from its own folder.</summary>
    public string PendingRoot => Path.Combine(DataRoot, "pending");

    /// <summary>Where uploads and downloads are unpacked before they are validated and moved into place.</summary>
    public string StagingRoot => Path.Combine(DataRoot, "staging");

    /// <summary>Replaced folders wait here until they can be deleted.</summary>
    public string TrashRoot => Path.Combine(DataRoot, "trash");

    /// <summary>Resolves <see cref="PluginzOptions.PluginsPath"/> and <see cref="PluginzOptions.DataPath"/> against the content root.</summary>
    /// <param name="options">The paths to resolve. A relative path is relative to <paramref name="contentRootPath"/>.</param>
    /// <param name="contentRootPath">The host content root.</param>
    /// <returns>Absolute paths. The folders are not created.</returns>
    public static PluginPaths From(PluginzOptions options, string contentRootPath) => new(
        contentRootPath,
        Path.GetFullPath(options.PluginsPath, contentRootPath),
        Path.GetFullPath(options.DataPath, contentRootPath));

    /// <summary>The folder a plugin with this system name occupies.</summary>
    /// <param name="systemName">The system name. It is used as the folder name with no further checks.</param>
    /// <returns>The path under <see cref="PluginsRoot"/>.</returns>
    public string PluginDirectory(string systemName) => Path.Combine(PluginsRoot, systemName);

    /// <summary>Creates <see cref="PluginsRoot"/> and <see cref="DataRoot"/> when they are missing. The state, shadow, and staging folders are left for later.</summary>
    public void EnsureCreated()
    {
        Directory.CreateDirectory(PluginsRoot);
        Directory.CreateDirectory(DataRoot);
    }
}

/// <summary>Written to <c>.pluginz/origin.json</c> when Pluginz installs a plugin, so it can tell where it came from.</summary>
public sealed class PluginOriginRecord
{
    /// <summary>How the folder was added.</summary>
    public PluginOrigin Origin { get; set; }

    /// <summary>The NuGet package id. <see langword="null"/> for a folder or an archive.</summary>
    public string? PackageId { get; set; }

    /// <summary>The feed name or the uploaded file name.</summary>
    public string? Source { get; set; }

    /// <summary>When the record was created, in UTC. The default is the current time.</summary>
    public DateTime InstalledUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Reads <c>.pluginz/origin.json</c> from a plugin folder.</summary>
    /// <param name="pluginDirectory">The plugin folder.</param>
    /// <returns>The record, or <see langword="null"/> when the file is missing or cannot be read.</returns>
    public static PluginOriginRecord? TryRead(string pluginDirectory)
    {
        string path = Path.Combine(pluginDirectory, PluginNames.MetadataFolderName, "origin.json");
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<PluginOriginRecord>(File.ReadAllText(path), PluginzJson.Options);
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return null;
        }
    }

    /// <summary>Creates <c>.pluginz</c> in the plugin folder and writes this record as <c>origin.json</c>.</summary>
    /// <param name="pluginDirectory">The plugin folder.</param>
    public void Write(string pluginDirectory)
    {
        string folder = Path.Combine(pluginDirectory, PluginNames.MetadataFolderName);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "origin.json"), JsonSerializer.Serialize(this, PluginzJson.Options));
    }
}