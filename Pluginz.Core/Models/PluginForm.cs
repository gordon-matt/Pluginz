namespace Pluginz.Models;

/// <summary>The settings an administrator may override without touching the plugin's files.</summary>
public sealed class PluginForm
{
    /// <summary>The plugin to update. The lookup ignores case.</summary>
    public string SystemName { get; set; } = string.Empty;

    /// <summary>
    /// Leave empty to use the name from the manifest. A name equal to the manifest stores no override.
    /// More than 200 characters is rejected.
    /// </summary>
    public string? FriendlyName { get; set; }

    /// <summary>Leave null to use the order from the manifest.</summary>
    public int? DisplayOrder { get; set; }

    /// <summary>Leave null to use the tenants from the manifest. An empty list means every tenant.</summary>
    public List<string>? Tenants { get; set; }

    /// <summary>Leave null to use the roles from the manifest. An empty list means every role.</summary>
    public List<string>? Roles { get; set; }
}

/// <summary>A NuGet package that can be installed as a plugin.</summary>
public sealed class PluginPackageInfo
{
    /// <summary>The NuGet package id.</summary>
    public string PackageId { get; set; } = string.Empty;

    /// <summary>The package version, in NuGet normalized form.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>The package title. <see langword="null"/> when the package has none.</summary>
    public string? Title { get; set; }

    /// <summary>The package authors, as the feed reported them.</summary>
    public string? Authors { get; set; }

    /// <summary>The package description.</summary>
    public string? Description { get; set; }

    /// <summary>The package tags, as the feed reported them.</summary>
    public string? Tags { get; set; }

    /// <summary>The package icon URL.</summary>
    public string? IconUrl { get; set; }

    /// <summary>The package project URL.</summary>
    public string? ProjectUrl { get; set; }

    /// <summary>The download count reported by the feed. <see langword="null"/> when the feed has none.</summary>
    public long? DownloadCount { get; set; }

    /// <summary>The name of the feed that returned this package.</summary>
    public string? Source { get; set; }

    /// <summary><see langword="true"/> when <see cref="Version"/> is a prerelease.</summary>
    public bool IsPrerelease { get; set; }

    /// <summary>
    /// The system name of the plugin this package maps to, or <see langword="null"/> when none is installed.
    /// A match is the origin package id, or a system name equal to <see cref="PackageId"/>.
    /// </summary>
    public string? InstalledSystemName { get; set; }

    /// <summary>The manifest version of the installed plugin, or <see langword="null"/> when none is installed.</summary>
    public string? InstalledVersion { get; set; }
}

/// <summary>A newer version of an installed NuGet plugin.</summary>
public sealed class PluginUpdateInfo
{
    /// <summary>The installed plugin that has a newer package.</summary>
    public string SystemName { get; set; } = string.Empty;

    /// <summary>The NuGet package id recorded when the plugin was installed.</summary>
    public string PackageId { get; set; } = string.Empty;

    /// <summary>The version recorded in the plugin manifest.</summary>
    public string CurrentVersion { get; set; } = string.Empty;

    /// <summary>The newest version found on the configured feeds.</summary>
    public string LatestVersion { get; set; } = string.Empty;
}