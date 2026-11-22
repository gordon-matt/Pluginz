namespace Pluginz.Packages;

/// <summary>
/// Finds plugins on NuGet feeds and installs them. An installed package is added to the plugins folder together with
/// the dependencies the host does not already provide. It is discovered, not installed.
/// Call <see cref="Management.IPluginManager.InstallAsync"/> next.
/// </summary>
/// <remarks>
/// Pluginz does not verify NuGet package signatures. Install only from feeds you trust. Plugin code runs inside the host.
/// </remarks>
public interface IPluginPackageService
{
    /// <summary>Searches every configured feed.</summary>
    /// <param name="query">Text matched by the feed. <see langword="null"/> or blank leaves only the tag filter.</param>
    /// <param name="includePrerelease">When <see langword="false"/>, prerelease versions are dropped after the feed responds.</param>
    /// <param name="skip">How many matches each feed skips.</param>
    /// <param name="take">How many matches each feed returns.</param>
    /// <param name="cancellationToken">Cancels the feed calls.</param>
    /// <returns>
    /// The matches, newest version per package id, ordered by download count and then package id.
    /// <see cref="PluginPackageInfo.InstalledSystemName"/> is set when a plugin's package id or system name matches.
    /// An error only when every feed fails and nothing was found. A feed that fails is omitted while another succeeds.
    /// </returns>
    /// <remarks>
    /// A remote feed is searched with the configured tag. A folder feed is searched with <paramref name="query"/> and then filtered by that tag.
    /// An empty <see cref="PluginzNuGetOptions.Sources"/> list searches nuget.org.
    /// </remarks>
    Task<Result<IReadOnlyList<PluginPackageInfo>>> SearchAsync(
        string? query,
        bool includePrerelease = false,
        int skip = 0,
        int take = 30,
        CancellationToken cancellationToken = default);

    /// <summary>The versions a package has on the configured feeds, newest first.</summary>
    /// <param name="packageId">The package id. It must start with a letter or digit and use only letters, digits, <c>.</c>, <c>_</c>, and <c>-</c>, and be at most 100 characters.</param>
    /// <param name="includePrerelease">When <see langword="false"/>, prerelease versions are omitted.</param>
    /// <param name="cancellationToken">Cancels the feed calls.</param>
    /// <returns>The versions. Invalid when the id is not a package id. A feed that fails is skipped, and a package that is missing is an empty list.</returns>
    Task<Result<IReadOnlyList<string>>> GetVersionsAsync(
        string packageId,
        bool includePrerelease = false,
        CancellationToken cancellationToken = default);

    /// <summary>Downloads a package and its dependencies from the feeds and adds the plugin. A null version means the latest.</summary>
    /// <param name="packageId">The package id.</param>
    /// <param name="version">The version to download. <see langword="null"/> or blank selects the latest.</param>
    /// <param name="includePrerelease">
    /// Allows a prerelease when <paramref name="version"/> is omitted.
    /// <see cref="PluginzNuGetOptions.IncludePrerelease"/> does the same. A version that is named is downloaded as given.
    /// </param>
    /// <param name="cancellationToken">Cancels the download and the folder install.</param>
    /// <returns>
    /// The discovered plugin. It is not installed. Invalid for a bad id or version, a package over
    /// <see cref="PluginzNuGetOptions.MaxPackageMegabytes"/>, a file that is not a package, or a package with no assembly for
    /// <see cref="PluginzNuGetOptions.TargetFramework"/>. Not found when the package or version is missing.
    /// An error when a dependency cannot be found or the dependency count passes <see cref="PluginzNuGetOptions.MaxDependencyPackages"/>.
    /// A dependency the host already provides is not copied. A dependency that is itself an installed plugin becomes a plugin dependency.
    /// </returns>
    Task<Result<PluginInfo>> InstallAsync(
        string packageId,
        string? version = null,
        bool includePrerelease = false,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a plugin from a .nupkg file. Dependencies that the package needs are fetched from the feeds.</summary>
    /// <param name="package">The package stream. It is copied before it is read.</param>
    /// <param name="fileName">Stored as the plugin's source and used in failure messages. <see langword="null"/> uses a generic name.</param>
    /// <param name="cancellationToken">Cancels the copy, the dependency downloads, and the folder install.</param>
    /// <returns>
    /// The discovered plugin. Forbidden when <see cref="PluginzOptions.AllowUpload"/> is off.
    /// The same package and dependency failures as <see cref="InstallAsync(string, string?, bool, CancellationToken)"/> apply.
    /// </returns>
    Task<Result<PluginInfo>> InstallFromFileAsync(
        Stream package,
        string? fileName = null,
        CancellationToken cancellationToken = default);

    /// <summary>Compares every plugin that came from NuGet with the latest version on its feeds.</summary>
    /// <param name="includePrerelease">
    /// Offers a prerelease as the latest version. <see cref="PluginzNuGetOptions.IncludePrerelease"/> does the same,
    /// and a plugin whose installed version is already a prerelease is compared with prereleases too.
    /// </param>
    /// <param name="cancellationToken">Cancels the version lookups.</param>
    /// <returns>
    /// Plugins whose latest feed version is newer than the manifest version. A plugin whose version cannot be parsed is skipped.
    /// Only plugins recorded with a NuGet origin and a package id are checked.
    /// </returns>
    Task<Result<IReadOnlyList<PluginUpdateInfo>>> GetUpdatesAsync(
        bool includePrerelease = false,
        CancellationToken cancellationToken = default);
}