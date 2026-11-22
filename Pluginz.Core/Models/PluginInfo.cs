namespace Pluginz.Models;

/// <summary>Where a plugin came from.</summary>
public enum PluginOrigin
{
    /// <summary>A folder that someone copied into the plugins folder.</summary>
    Folder,

    /// <summary>Extracted from a zip file that was uploaded.</summary>
    Archive,

    /// <summary>Installed from a NuGet package.</summary>
    NuGet,
}

/// <summary>The state of a plugin in this process.</summary>
public enum PluginStatus
{
    /// <summary>Found on disk but not installed. Nothing of it is loaded.</summary>
    NotInstalled,

    /// <summary>Installed, but turned off.</summary>
    Disabled,

    /// <summary>Installed, enabled, loaded and running.</summary>
    Active,

    /// <summary>Installed and enabled, but loaded only after the host restarts.</summary>
    PendingActivation,

    /// <summary>Still loaded, but it was disabled or uninstalled. It stops after the host restarts.</summary>
    PendingDeactivation,

    /// <summary>Installed and enabled, but it could not be loaded. See <see cref="PluginInfo.Problems"/>.</summary>
    Failed,

    /// <summary>The manifest is invalid or the plugin does not fit this host. See <see cref="PluginInfo.Problems"/>.</summary>
    Incompatible,
}

/// <summary>A read-only snapshot of a plugin. Safe to cache and to pass to UI code.</summary>
public sealed record PluginInfo
{
    /// <summary>The unique key and folder name.</summary>
    public required string SystemName { get; init; }

    /// <summary>The name shown in the admin. An administrator override wins, then the manifest, then <see cref="SystemName"/>.</summary>
    public required string FriendlyName { get; init; }

    /// <summary>The manifest group, used to group and filter plugins.</summary>
    public string? Group { get; init; }

    /// <summary>The version in the manifest on disk.</summary>
    public required string Version { get; init; }

    /// <summary>The version that is loaded in this process, when it differs from <see cref="Version"/>.</summary>
    public string? LoadedVersion { get; init; }

    /// <summary>A newer version that is staged on disk and replaces <see cref="Version"/> at the next start.</summary>
    public string? PendingVersion { get; init; }

    /// <summary>The author from the manifest.</summary>
    public string? Author { get; init; }

    /// <summary>The description from the manifest.</summary>
    public string? Description { get; init; }

    /// <summary>The sort order. An administrator override wins over the manifest. Lower numbers come first.</summary>
    public int DisplayOrder { get; init; }

    /// <summary>The absolute path of the plugin folder.</summary>
    public required string DirectoryPath { get; init; }

    /// <summary>The main assembly file name, with the <c>{SystemName}.dll</c> default applied.</summary>
    public required string AssemblyFileName { get; init; }

    /// <summary>Where the folder came from. A folder with no origin record is <see cref="PluginOrigin.Folder"/>.</summary>
    public PluginOrigin Origin { get; init; }

    /// <summary>The NuGet package id, for plugins installed from a package.</summary>
    public string? PackageId { get; init; }

    /// <summary>The feed or file that the plugin came from.</summary>
    public string? Source { get; init; }

    /// <summary><see langword="true"/> when an administrator has installed the plugin. The files can exist before this is set.</summary>
    public bool IsInstalled { get; init; }

    /// <summary><see langword="true"/> when the installed plugin is turned on. It is still loaded only after a restart.</summary>
    public bool IsEnabled { get; init; }

    /// <summary>What this process is doing with the plugin.</summary>
    public PluginStatus Status { get; init; }

    /// <summary>True when the host must restart for the plugin's current state to take effect.</summary>
    public bool RestartRequired { get; init; }

    /// <summary>Why the plugin is incompatible or failed to load. Empty when there is nothing to report.</summary>
    public IReadOnlyList<string> Problems { get; init; } = [];

    /// <summary>Other plugins the manifest requires before this one can activate.</summary>
    public IReadOnlyList<PluginDependency> Dependencies { get; init; } = [];

    /// <summary>Tenants that may use the plugin. Empty means every tenant. An administrator override replaces the manifest.</summary>
    public IReadOnlyList<string> Tenants { get; init; } = [];

    /// <summary>Roles that may use the plugin. Empty means every role. An administrator override replaces the manifest.</summary>
    public IReadOnlyList<string> Roles { get; init; } = [];

    /// <summary>Tags from the manifest.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>The icon URL from the manifest.</summary>
    public string? IconUrl { get; init; }

    /// <summary>The project URL from the manifest.</summary>
    public string? ProjectUrl { get; init; }

    /// <summary>The license from the manifest.</summary>
    public string? License { get; init; }

    /// <summary>The settings page URL reported by the plugin, when it is loaded and has one.</summary>
    public string? ConfigurationUrl { get; init; }

    /// <summary>True while the plugin is loaded and running.</summary>
    public bool IsActive => Status is PluginStatus.Active or PluginStatus.PendingDeactivation;
}