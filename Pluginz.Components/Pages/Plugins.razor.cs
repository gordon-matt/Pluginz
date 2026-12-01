using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Hosting;

namespace Pluginz.Components.Pages;

/// <summary>The installed-plugins page. It lists every plugin, edits overrides, and runs install, enable, upload, and delete.</summary>
public partial class Plugins : IDisposable
{
    /// <summary>Supplies the list and raises <see cref="IPluginRegistry.Changed"/> when a plugin changes.</summary>
    [Inject]
    public IPluginRegistry Registry { get; set; } = default!;

    /// <summary>Installs, uninstalls, enables, disables, updates, deletes, and rescans.</summary>
    [Inject]
    public IPluginManager Manager { get; set; } = default!;

    /// <summary>Accepts an uploaded zip when <see cref="PluginzOptions.AllowUpload"/> is on.</summary>
    [Inject]
    public IPluginArchiveInstaller Archives { get; set; } = default!;

    /// <summary>Authentication, upload, and restart settings for this page.</summary>
    [Inject]
    public IOptions<PluginzOptions> Options { get; set; } = default!;

    /// <summary>Used to check access and to resolve <see cref="IPluginPackageService"/> when NuGet is registered.</summary>
    [Inject]
    public IServiceProvider Services { get; set; } = default!;

    /// <summary>Stops the host when the administrator uses Restart and <see cref="PluginzOptions.AllowRestart"/> is on.</summary>
    [Inject]
    public IHostApplicationLifetime Lifetime { get; set; } = default!;

    /// <summary>Shows the result of each change.</summary>
    [Inject]
    public ToastService Toasts { get; set; } = default!;

    /// <summary>Confirms uninstall and delete.</summary>
    [Inject]
    public DialogService Dialogs { get; set; } = default!;

    private enum PluginFilter
    {
        All,
        Active,
        Available,
        Problems,
    }

    private List<PluginInfo> plugins = [];
    private List<PluginInfo> visible = [];
    private PluginInfo? selected;
    private PluginForm form = new();
    private int? displayOrder;
    private string tenantsText = string.Empty;
    private string rolesText = string.Empty;
    private PluginFilter filter = PluginFilter.All;
    private string? search;
    private string? loadError;
    private bool loading = true;
    private bool denied;
    private bool canManage;
    private bool restartRequired;
    private bool showUpload;
    private bool busy;
    private int uploadKey;

    private IPluginPackageService? Packages => Services.GetService<IPluginPackageService>();

    /// <inheritdoc/>
    protected override async Task OnInitializedAsync()
    {
        if (!await PluginzAccess.CanReadAsync(Options.Value, Services))
        {
            denied = true;
            loading = false;
            return;
        }

        canManage = await PluginzAccess.CanManageAsync(Options.Value, Services);
        Registry.Changed += OnRegistryChanged;
        Load();
        loading = false;
    }

    /// <summary>Stops listening for plugin changes.</summary>
    public void Dispose() => Registry.Changed -= OnRegistryChanged;

    private void OnRegistryChanged(object? sender, PluginChangedEventArgs args) =>
        _ = InvokeAsync(() =>
        {
            Load();
            StateHasChanged();
        });

    private void Load()
    {
        try
        {
            plugins = [.. Registry.GetAll()];
            restartRequired = Registry.RestartRequired;
            loadError = null;

            if (selected is not null)
            {
                selected = Registry.Find(selected.SystemName);
            }
        }
        catch (Exception ex)
        {
            loadError = ex.Message;
        }

        ApplyFilter();
    }

    private void ApplyFilter() =>
        visible = [.. plugins.Where(plugin => Matches(plugin, filter) && MatchesSearch(plugin))];

    private bool MatchesSearch(PluginInfo plugin) =>
        string.IsNullOrWhiteSpace(search)
        || plugin.FriendlyName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || plugin.SystemName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || (plugin.Description?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
        || (plugin.Group?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);

    private static bool Matches(PluginInfo plugin, PluginFilter filter) => filter switch
    {
        PluginFilter.Active => plugin.IsActive,
        PluginFilter.Available => !plugin.IsInstalled,
        PluginFilter.Problems => plugin.Status is PluginStatus.Failed or PluginStatus.Incompatible,
        _ => true,
    };

    private int Count(PluginFilter value) => plugins.Count(plugin => Matches(plugin, value));

    private void SetFilter(PluginFilter value)
    {
        filter = value;
        ApplyFilter();
    }

    private void OnSearchChanged(string? value)
    {
        search = value;
        ApplyFilter();
    }

    private void ToggleUpload() => showUpload = !showUpload;

    private void Select(PluginInfo plugin)
    {
        selected = plugin;
        form = new PluginForm { SystemName = plugin.SystemName, FriendlyName = plugin.FriendlyName };
        displayOrder = plugin.DisplayOrder;
        tenantsText = string.Join(", ", plugin.Tenants);
        rolesText = string.Join(", ", plugin.Roles);
    }

    private void CloseDetails() => selected = null;

    private async Task SaveAsync()
    {
        form.DisplayOrder = displayOrder;
        form.Tenants = Split(tenantsText);
        form.Roles = Split(rolesText);

        await RunAsync(() => Manager.UpdateAsync(form), T[PluginzStrings.Notice.Saved]);
    }

    private Task InstallAsync(PluginInfo plugin) =>
        RunAsync(() => Manager.InstallAsync(plugin.SystemName), result => result.IsActive
            ? T[PluginzStrings.Notice.Installed, plugin.FriendlyName]
            : T[PluginzStrings.Notice.InstalledLater, plugin.FriendlyName]);

    private Task EnableAsync(PluginInfo plugin) =>
        RunAsync(() => Manager.EnableAsync(plugin.SystemName), result => result.Status == PluginStatus.Active
            ? T[PluginzStrings.Notice.Enabled, plugin.FriendlyName]
            : T[PluginzStrings.Notice.EnabledLater, plugin.FriendlyName]);

    private Task DisableAsync(PluginInfo plugin) =>
        RunAsync(() => Manager.DisableAsync(plugin.SystemName), result => result.IsActive
            ? T[PluginzStrings.Notice.DisabledLater, plugin.FriendlyName]
            : T[PluginzStrings.Notice.Disabled, plugin.FriendlyName]);

    private async Task UninstallAsync(PluginInfo plugin)
    {
        bool confirmed = await Dialogs.ConfirmAsync(
            T[PluginzStrings.Notice.UninstallTitle, plugin.FriendlyName],
            T[PluginzStrings.Notice.UninstallBody],
            T[PluginzStrings.List.Uninstall],
            isDestructive: true);

        if (confirmed)
        {
            await RunAsync(() => Manager.UninstallAsync(plugin.SystemName), T[PluginzStrings.Notice.Uninstalled, plugin.FriendlyName]);
        }
    }

    private async Task DeleteAsync(PluginInfo plugin)
    {
        bool confirmed = await Dialogs.ConfirmAsync(
            T[PluginzStrings.Notice.DeleteTitle, plugin.FriendlyName],
            T[PluginzStrings.Notice.DeleteBody],
            T[PluginzStrings.Common.Delete],
            isDestructive: true);

        if (!confirmed)
        {
            return;
        }

        busy = true;
        var deleted = await Manager.DeleteAsync(plugin.SystemName);
        busy = false;

        if (!deleted.IsSuccess)
        {
            Toasts.ShowFailure(deleted);
            return;
        }

        if (selected?.SystemName == plugin.SystemName)
        {
            selected = null;
        }

        Toasts.Success(T[PluginzStrings.Notice.Deleted, plugin.FriendlyName]);
        Load();
    }

    private async Task RescanAsync()
    {
        busy = true;
        var rescanned = await Manager.RescanAsync();
        busy = false;

        if (!rescanned.IsSuccess)
        {
            Toasts.ShowFailure(rescanned);
            return;
        }

        Load();
        Toasts.Info(T[PluginzStrings.Notice.Rescanned]);
    }

    private async Task RestartAsync()
    {
        bool confirmed = await Dialogs.ConfirmAsync(
            T[PluginzStrings.Notice.RestartTitle],
            T[PluginzStrings.Notice.RestartBody],
            T[PluginzStrings.Notice.Restart],
            isDestructive: true);

        if (confirmed)
        {
            Toasts.Info(T[PluginzStrings.Notice.Restarting]);
            Lifetime.StopApplication();
        }
    }

    private async Task UploadAsync(InputFileChangeEventArgs args)
    {
        var file = args.File;
        long maxBytes = (long)Options.Value.MaxUploadMegabytes * 1024 * 1024;

        if (file.Size > maxBytes)
        {
            Toasts.Error(T[PluginzStrings.Notice.FileTooLarge, Options.Value.MaxUploadMegabytes]);
            return;
        }

        bool isPackage = file.Name.EndsWith(".nupkg", StringComparison.OrdinalIgnoreCase);
        if (!isPackage && !file.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            Toasts.Error(T[PluginzStrings.Notice.ChooseArchive]);
            return;
        }

        if (isPackage && Packages is null)
        {
            Toasts.Error(T[PluginzStrings.Notice.NuGetOff]);
            return;
        }

        busy = true;
        string temp = Path.Combine(Path.GetTempPath(), $"pluginz-{Guid.NewGuid():N}.upload");

        try
        {
            // The archive readers need a seekable stream, and a browser upload is not one.
            await using (var target = File.Create(temp))
            await using (var source = file.OpenReadStream(maxBytes))
            {
                await source.CopyToAsync(target);
            }

            await using var stream = File.OpenRead(temp);
            var added = isPackage
                ? await Packages!.InstallFromFileAsync(stream, file.Name)
                : await Archives.InstallAsync(stream, file.Name);

            if (!added.IsSuccess)
            {
                Toasts.ShowFailure(added);
                return;
            }

            showUpload = false;
            uploadKey++;
            Toasts.Success(T[PluginzStrings.Notice.Added, added.Value.FriendlyName]);
            Load();
        }
        finally
        {
            busy = false;
            TryDelete(temp);
        }
    }

    private Task RunAsync(Func<Task<Result<PluginInfo>>> action, string success) =>
        RunAsync(action, _ => success);

    private async Task RunAsync(Func<Task<Result<PluginInfo>>> action, Func<PluginInfo, string> success)
    {
        busy = true;
        var result = await action();
        busy = false;

        if (!result.IsSuccess)
        {
            Toasts.ShowFailure(result);
            return;
        }

        Toasts.Success(success(result.Value));
        Load();
    }

    private static List<string> Split(string text) =>
        [.. text.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

    private static bool HasImage(PluginInfo plugin) =>
        plugin.IconUrl is not null
        && (plugin.IconUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || plugin.IconUrl.StartsWith("/", StringComparison.Ordinal));

    private string SourceText(PluginInfo plugin) => plugin.Origin switch
    {
        PluginOrigin.NuGet => string.IsNullOrWhiteSpace(plugin.Source) ? T[PluginzStrings.Origin.NuGet] : T[PluginzStrings.Origin.NuGetFrom, plugin.Source],
        PluginOrigin.Archive => string.IsNullOrWhiteSpace(plugin.Source) ? T[PluginzStrings.Origin.Uploaded] : T[PluginzStrings.Origin.UploadedFrom, plugin.Source],
        _ => T[PluginzStrings.Origin.Folder],
    };

    private string StatusText(PluginInfo plugin) => plugin.Status switch
    {
        PluginStatus.Active => T[PluginzStrings.Status.Active],
        PluginStatus.PendingActivation => T[PluginzStrings.Status.PendingStart],
        PluginStatus.PendingDeactivation => T[PluginzStrings.Status.PendingStop],
        PluginStatus.Disabled => T[PluginzStrings.Status.Disabled],
        PluginStatus.Failed => T[PluginzStrings.Status.Failed],
        PluginStatus.Incompatible => T[PluginzStrings.Status.Incompatible],
        _ => T[PluginzStrings.Status.NotInstalled],
    };

    private static string StatusClass(PluginInfo plugin) => plugin.Status switch
    {
        PluginStatus.Active => "nf-badge-success",
        PluginStatus.PendingActivation or PluginStatus.PendingDeactivation => "nf-badge-warning",
        PluginStatus.Failed or PluginStatus.Incompatible => "nf-badge-danger",
        _ => "nf-badge-muted",
    };

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Best effort. The system temp folder is cleaned up eventually.
        }
    }
}