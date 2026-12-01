using NuGet.Versioning;
using Pluginz.Discovery;
using Pluginz.Hosting;
using Pluginz.Registry;

namespace Pluginz.Management;

internal sealed class PluginManager(PluginRuntime runtime, IServiceProvider services, ILogger<PluginManager> logger) : IPluginManager
{
    private const int MaxNameLength = 200;

    private PluginRegistry Registry => runtime.RegistryInternal;

    private string Text(string key, params object[] arguments) => PluginzText.Format(services, key, arguments);

    public Task<Result<PluginInfo>> InstallAsync(string systemName, CancellationToken cancellationToken = default) =>
        RunAsync(systemName, async entry =>
        {
            if (entry.Problems.Count > 0)
            {
                return Invalid(systemName, Text(PluginzStrings.Errors.CannotInstall, string.Join(' ', entry.Problems)));
            }

            if (entry.State.Installed)
            {
                return Result<PluginInfo>.Conflict(Text(PluginzStrings.Errors.AlreadyInstalled, entry.FriendlyName));
            }

            string? missing = FindUnmetDependencies(entry);
            if (missing is not null)
            {
                return Invalid(systemName, missing);
            }

            try
            {
                await runtime.RunHookAsync(entry, PluginHook.Install, services, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "The install step of plugin {SystemName} failed", systemName);
                return Result<PluginInfo>.Error(Text(PluginzStrings.Errors.InstallFailed, entry.FriendlyName, ex.Message));
            }

            runtime.StateStore.Update(document =>
            {
                var state = document.GetOrAdd(entry.SystemName);
                state.Installed = true;
                state.Enabled = true;
                state.InstalledVersion = entry.Manifest.Version;
                state.InstalledUtc = DateTime.UtcNow;
            });

            return Finish(entry, PluginChangeKind.Installed);
        },
        cancellationToken);

    public Task<Result<PluginInfo>> UninstallAsync(string systemName, CancellationToken cancellationToken = default) =>
        RunAsync(systemName, async entry =>
        {
            if (!entry.State.Installed)
            {
                return Result<PluginInfo>.Conflict(Text(PluginzStrings.Errors.NotInstalled, entry.FriendlyName));
            }

            var dependents = FindDependents(entry, installedOnly: true);
            if (dependents.Count > 0)
            {
                return Invalid(
                    systemName,
                    Text(
                        dependents.Count == 1 ? PluginzStrings.Errors.UninstallFirstOne : PluginzStrings.Errors.UninstallFirstMany,
                        string.Join(", ", dependents),
                        entry.FriendlyName));
            }

            try
            {
                await runtime.RunHookAsync(entry, PluginHook.Uninstall, services, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                if (entry.Instance is not null)
                {
                    logger.LogError(ex, "The uninstall step of plugin {SystemName} failed", systemName);
                    return Result<PluginInfo>.Error(Text(PluginzStrings.Errors.UninstallFailed, entry.FriendlyName, ex.Message));
                }

                // The plugin could not even be loaded. Do not trap the administrator with a plugin that cannot be removed.
                logger.LogWarning(ex, "Plugin {SystemName} could not be loaded to run its uninstall step. Removing it anyway", systemName);
            }

            runtime.StateStore.Update(document =>
            {
                var state = document.GetOrAdd(entry.SystemName);
                state.Installed = false;
                state.Enabled = false;
            });

            return Finish(entry, PluginChangeKind.Uninstalled);
        },
        cancellationToken);

    public Task<Result<PluginInfo>> EnableAsync(string systemName, CancellationToken cancellationToken = default) =>
        RunAsync(systemName, entry =>
        {
            if (!entry.State.Installed)
            {
                return Task.FromResult(Result<PluginInfo>.Conflict(Text(PluginzStrings.Errors.InstallFirst, entry.FriendlyName)));
            }

            if (entry.State.Enabled)
            {
                return Task.FromResult(Result<PluginInfo>.Conflict(Text(PluginzStrings.Errors.AlreadyEnabled, entry.FriendlyName)));
            }

            string? missing = FindUnmetDependencies(entry);
            if (missing is not null)
            {
                return Task.FromResult(Invalid(systemName, missing));
            }

            runtime.StateStore.Update(document => document.GetOrAdd(entry.SystemName).Enabled = true);
            return Task.FromResult(Finish(entry, PluginChangeKind.Enabled));
        },
        cancellationToken);

    public Task<Result<PluginInfo>> DisableAsync(string systemName, CancellationToken cancellationToken = default) =>
        RunAsync(systemName, entry =>
        {
            if (!entry.State.Installed || !entry.State.Enabled)
            {
                return Task.FromResult(Result<PluginInfo>.Conflict(Text(PluginzStrings.Errors.NotEnabled, entry.FriendlyName)));
            }

            var dependents = FindDependents(entry, installedOnly: false).Where(name => IsEnabled(name)).ToList();
            if (dependents.Count > 0)
            {
                return Task.FromResult(Invalid(
                    systemName,
                    Text(
                        dependents.Count == 1 ? PluginzStrings.Errors.DisableFirstOne : PluginzStrings.Errors.DisableFirstMany,
                        string.Join(", ", dependents),
                        entry.FriendlyName)));
            }

            runtime.StateStore.Update(document => document.GetOrAdd(entry.SystemName).Enabled = false);
            return Task.FromResult(Finish(entry, PluginChangeKind.Disabled));
        },
        cancellationToken);

    public Task<Result<PluginInfo>> UpdateAsync(PluginForm form, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(form);

        return RunAsync(form.SystemName, entry =>
        {
            string? name = form.FriendlyName?.Trim();
            if (name is { Length: > MaxNameLength })
            {
                return Task.FromResult(Result<PluginInfo>.Invalid(new ValidationError(nameof(form.FriendlyName), Text(PluginzStrings.Errors.NameTooLong))));
            }

            // Keep an override only when it differs from the manifest, so that a plugin update can still change the rest.
            var manifest = entry.Manifest;
            var tenants = Clean(form.Tenants);
            var roles = Clean(form.Roles);

            runtime.StateStore.Update(document =>
            {
                var state = document.GetOrAdd(entry.SystemName);
                state.FriendlyName = string.IsNullOrWhiteSpace(name) || name == manifest.FriendlyName ? null : name;
                state.DisplayOrder = form.DisplayOrder == manifest.DisplayOrder ? null : form.DisplayOrder;
                state.Tenants = tenants is not null && tenants.SequenceEqual(manifest.Tenants, StringComparer.OrdinalIgnoreCase) ? null : tenants;
                state.Roles = roles is not null && roles.SequenceEqual(manifest.Roles, StringComparer.OrdinalIgnoreCase) ? null : roles;
            });

            return Task.FromResult(Finish(entry, PluginChangeKind.Updated));
        },
        cancellationToken);
    }

    public async Task<Result> DeleteAsync(string systemName, CancellationToken cancellationToken = default)
    {
        await runtime.Gate.WaitAsync(cancellationToken);
        try
        {
            var entry = Registry.FindEntry(systemName);
            if (entry is null)
            {
                return Result.NotFound(Text(PluginzStrings.Errors.NotInList));
            }

            if (entry.State.Installed)
            {
                return Result.Conflict(Text(PluginzStrings.Errors.UninstallBeforeDelete, entry.FriendlyName));
            }

            if (entry.IsLoaded && !runtime.Options.ShadowCopy)
            {
                return Result.Conflict(Text(PluginzStrings.Errors.StillLoaded, entry.FriendlyName));
            }

            var dependents = FindDependents(entry, installedOnly: false);
            if (dependents.Count > 0)
            {
                return Result.Conflict(Text(
                    dependents.Count == 1 ? PluginzStrings.Errors.DependsOne : PluginzStrings.Errors.DependsMany,
                    string.Join(", ", dependents),
                    entry.FriendlyName));
            }

            try
            {
                DeleteDirectory(entry.Directory);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogError(ex, "Could not delete the folder of plugin {SystemName}", systemName);
                return Result.Error(Text(PluginzStrings.Errors.DeleteFailed, ex.Message));
            }

            runtime.StateStore.Update(document => document.Plugins.Remove(entry.SystemName));
            Registry.Remove(entry);
            Registry.Raise(entry.SystemName, PluginChangeKind.Deleted);
            return Result.Success();
        }
        finally
        {
            runtime.Gate.Release();
        }
    }

    public async Task<Result<IReadOnlyList<PluginInfo>>> RescanAsync(CancellationToken cancellationToken = default)
    {
        await runtime.Gate.WaitAsync(cancellationToken);
        try
        {
            Registry.Refresh();
            return Result<IReadOnlyList<PluginInfo>>.Success(Registry.GetAll());
        }
        finally
        {
            runtime.Gate.Release();
        }
    }

    private async Task<Result<PluginInfo>> RunAsync(
        string systemName,
        Func<PluginEntry, Task<Result<PluginInfo>>> action,
        CancellationToken cancellationToken)
    {
        await runtime.Gate.WaitAsync(cancellationToken);
        try
        {
            var entry = Registry.FindEntry(systemName);
            return entry is null
                ? Result<PluginInfo>.NotFound(Text(PluginzStrings.Errors.NotInList))
                : await action(entry);
        }
        finally
        {
            runtime.Gate.Release();
        }
    }

    private Result<PluginInfo> Finish(PluginEntry entry, PluginChangeKind kind)
    {
        Registry.Mutate(() => PluginRegistry.ApplyState(entry, runtime.StateStore.Load()));
        Registry.Raise(entry.SystemName, kind);
        logger.LogInformation("Plugin {SystemName}: {Change}", entry.SystemName, kind);
        return Result<PluginInfo>.Success(Registry.Find(entry.SystemName)!);
    }

    private static Result<PluginInfo> Invalid(string systemName, string message) =>
        Result<PluginInfo>.Invalid(new ValidationError(systemName, message));

    /// <summary>Null when every dependency is installed and enabled and in range. Otherwise a message that says what is missing.</summary>
    private string? FindUnmetDependencies(PluginEntry entry)
    {
        var problems = new List<string>();

        foreach (var dependency in entry.Manifest.Dependencies)
        {
            var found = Registry.FindEntry(dependency.SystemName);
            if (found is null)
            {
                problems.Add(Text(PluginzStrings.Errors.NotAvailable, dependency.SystemName));
            }
            else if (!found.State.Installed || !found.State.Enabled)
            {
                problems.Add(Text(PluginzStrings.Errors.EnableFirst, found.FriendlyName));
            }
            else if (dependency.Version is not null
                && VersionRange.TryParse(dependency.Version, out var range)
                && NuGetVersion.TryParse(found.Manifest.Version, out var version)
                && !range.Satisfies(version))
            {
                problems.Add(Text(PluginzStrings.Errors.WrongVersion, found.FriendlyName, dependency.Version, found.Manifest.Version));
            }
        }

        return problems.Count == 0 ? null : Text(PluginzStrings.Errors.Needs, entry.FriendlyName, string.Join(' ', problems));
    }

    private List<string> FindDependents(PluginEntry entry, bool installedOnly) => Registry.Read(entries => entries
        .Where(other => !ReferenceEquals(other, entry)
            && (!installedOnly || other.State.Installed)
            && other.Manifest.Dependencies.Any(d => string.Equals(d.SystemName, entry.SystemName, StringComparison.OrdinalIgnoreCase)))
        .Select(other => other.SystemName)
        .ToList());

    private bool IsEnabled(string systemName) => Registry.FindEntry(systemName) is { State: { Installed: true, Enabled: true } };

    private static List<string>? Clean(List<string>? values) => values is null
        ? null
        : [.. values.Select(v => v.Trim()).Where(v => v.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase)];

    private static void DeleteDirectory(string directory)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, recursive: true);
                }

                return;
            }
            catch (Exception ex) when (attempt < 3 && ex is IOException or UnauthorizedAccessException)
            {
                Thread.Sleep(150 * attempt);
            }
        }
    }
}