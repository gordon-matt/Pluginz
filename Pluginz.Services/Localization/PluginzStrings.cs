namespace Pluginz.Localization;

/// <summary>
/// Catalog keys for Pluginz. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// A host that adds another language uses these same keys.
/// </summary>
public static class PluginzStrings
{
    /// <summary>Key prefix. The value is <c>Pluginz/</c>.</summary>
    public const string Prefix = "Pluginz/";

    /// <summary>The host menu.</summary>
    public static class Nav
    {
        /// <summary>Catalog key <c>Pluginz/Nav.Plugins</c>.</summary>
        public const string Plugins = Prefix + "Nav.Plugins";
    }

    /// <summary>Words used on more than one page.</summary>
    public static class Common
    {
        /// <summary>Catalog key <c>Pluginz/Common.Loading</c>.</summary>
        public const string Loading = Prefix + "Common.Loading";

        /// <summary>Catalog key <c>Pluginz/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>Catalog key <c>Pluginz/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>Catalog key <c>Pluginz/Common.Install</c>.</summary>
        public const string Install = Prefix + "Common.Install";

        /// <summary>Catalog key <c>Pluginz/Common.Plugin</c>.</summary>
        public const string Plugin = Prefix + "Common.Plugin";

        /// <summary>Catalog key <c>Pluginz/Common.Version</c>.</summary>
        public const string Version = Prefix + "Common.Version";

        /// <summary>Catalog key <c>Pluginz/Common.Group</c>.</summary>
        public const string Group = Prefix + "Common.Group";

        /// <summary>Catalog key <c>Pluginz/Common.Source</c>.</summary>
        public const string Source = Prefix + "Common.Source";

        /// <summary>Catalog key <c>Pluginz/Common.Status</c>.</summary>
        public const string Status = Prefix + "Common.Status";

        /// <summary>Catalog key <c>Pluginz/Common.Name</c>.</summary>
        public const string Name = Prefix + "Common.Name";

        /// <summary>Catalog key <c>Pluginz/Common.Search</c>.</summary>
        public const string Search = Prefix + "Common.Search";
    }

    /// <summary>The installed-plugins page.</summary>
    public static class List
    {
        /// <summary>Catalog key <c>Pluginz/List.Intro</c>.</summary>
        public const string Intro = Prefix + "List.Intro";

        /// <summary>Catalog key <c>Pluginz/List.Browse</c>.</summary>
        public const string Browse = Prefix + "List.Browse";

        /// <summary>Catalog key <c>Pluginz/List.AddFile</c>.</summary>
        public const string AddFile = Prefix + "List.AddFile";

        /// <summary>Catalog key <c>Pluginz/List.Rescan</c>.</summary>
        public const string Rescan = Prefix + "List.Rescan";

        /// <summary>Catalog key <c>Pluginz/List.DeniedTitle</c>.</summary>
        public const string DeniedTitle = Prefix + "List.DeniedTitle";

        /// <summary>Catalog key <c>Pluginz/List.DeniedBody</c>.</summary>
        public const string DeniedBody = Prefix + "List.DeniedBody";

        /// <summary>Catalog key <c>Pluginz/List.RestartNeeded</c>.</summary>
        public const string RestartNeeded = Prefix + "List.RestartNeeded";

        /// <summary>Catalog key <c>Pluginz/List.RestartBody</c>.</summary>
        public const string RestartBody = Prefix + "List.RestartBody";

        /// <summary>Catalog key <c>Pluginz/List.RestartNow</c>.</summary>
        public const string RestartNow = Prefix + "List.RestartNow";

        /// <summary>Catalog key <c>Pluginz/List.UploadLabel</c>.</summary>
        public const string UploadLabel = Prefix + "List.UploadLabel";

        /// <summary>Catalog key <c>Pluginz/List.UploadHint</c>.</summary>
        public const string UploadHint = Prefix + "List.UploadHint";

        /// <summary>Catalog key <c>Pluginz/List.Search</c>.</summary>
        public const string Search = Prefix + "List.Search";

        /// <summary>Catalog key <c>Pluginz/List.All</c>.</summary>
        public const string All = Prefix + "List.All";

        /// <summary>Catalog key <c>Pluginz/List.Problems</c>.</summary>
        public const string Problems = Prefix + "List.Problems";

        /// <summary>Catalog key <c>Pluginz/List.ReadFailed</c>.</summary>
        public const string ReadFailed = Prefix + "List.ReadFailed";

        /// <summary>Catalog key <c>Pluginz/List.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "List.NoneTitle";

        /// <summary>Catalog key <c>Pluginz/List.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "List.NoneBody";

        /// <summary>Catalog key <c>Pluginz/List.NoMatchTitle</c>.</summary>
        public const string NoMatchTitle = Prefix + "List.NoMatchTitle";

        /// <summary>Catalog key <c>Pluginz/List.NoMatchBody</c>.</summary>
        public const string NoMatchBody = Prefix + "List.NoMatchBody";

        /// <summary>Catalog key <c>Pluginz/List.Next</c>. The text has <c>{0}</c>.</summary>
        public const string Next = Prefix + "List.Next";

        /// <summary>Catalog key <c>Pluginz/List.Running</c>. The text has <c>{0}</c>.</summary>
        public const string Running = Prefix + "List.Running";

        /// <summary>Catalog key <c>Pluginz/List.Configure</c>.</summary>
        public const string Configure = Prefix + "List.Configure";

        /// <summary>Catalog key <c>Pluginz/List.Disable</c>.</summary>
        public const string Disable = Prefix + "List.Disable";

        /// <summary>Catalog key <c>Pluginz/List.Enable</c>.</summary>
        public const string Enable = Prefix + "List.Enable";

        /// <summary>Catalog key <c>Pluginz/List.Uninstall</c>.</summary>
        public const string Uninstall = Prefix + "List.Uninstall";

        /// <summary>Catalog key <c>Pluginz/List.Details</c>.</summary>
        public const string Details = Prefix + "List.Details";

        /// <summary>Catalog key <c>Pluginz/List.SystemName</c>.</summary>
        public const string SystemName = Prefix + "List.SystemName";

        /// <summary>Catalog key <c>Pluginz/List.Author</c>.</summary>
        public const string Author = Prefix + "List.Author";

        /// <summary>Catalog key <c>Pluginz/List.License</c>.</summary>
        public const string License = Prefix + "List.License";

        /// <summary>Catalog key <c>Pluginz/List.Project</c>.</summary>
        public const string Project = Prefix + "List.Project";

        /// <summary>Catalog key <c>Pluginz/List.Assembly</c>.</summary>
        public const string Assembly = Prefix + "List.Assembly";

        /// <summary>Catalog key <c>Pluginz/List.Folder</c>.</summary>
        public const string Folder = Prefix + "List.Folder";

        /// <summary>Catalog key <c>Pluginz/List.Needs</c>.</summary>
        public const string Needs = Prefix + "List.Needs";

        /// <summary>Catalog key <c>Pluginz/List.Order</c>.</summary>
        public const string Order = Prefix + "List.Order";

        /// <summary>Catalog key <c>Pluginz/List.OrderHint</c>.</summary>
        public const string OrderHint = Prefix + "List.OrderHint";

        /// <summary>Catalog key <c>Pluginz/List.Tenants</c>.</summary>
        public const string Tenants = Prefix + "List.Tenants";

        /// <summary>Catalog key <c>Pluginz/List.EveryTenant</c>.</summary>
        public const string EveryTenant = Prefix + "List.EveryTenant";

        /// <summary>Catalog key <c>Pluginz/List.TenantsHint</c>.</summary>
        public const string TenantsHint = Prefix + "List.TenantsHint";

        /// <summary>Catalog key <c>Pluginz/List.Roles</c>.</summary>
        public const string Roles = Prefix + "List.Roles";

        /// <summary>Catalog key <c>Pluginz/List.EveryRole</c>.</summary>
        public const string EveryRole = Prefix + "List.EveryRole";

        /// <summary>Catalog key <c>Pluginz/List.RolesHint</c>.</summary>
        public const string RolesHint = Prefix + "List.RolesHint";
    }

    /// <summary>The state of a plugin.</summary>
    public static class Status
    {
        /// <summary>Catalog key <c>Pluginz/Status.Active</c>.</summary>
        public const string Active = Prefix + "Status.Active";

        /// <summary>Catalog key <c>Pluginz/Status.PendingStart</c>.</summary>
        public const string PendingStart = Prefix + "Status.PendingStart";

        /// <summary>Catalog key <c>Pluginz/Status.PendingStop</c>.</summary>
        public const string PendingStop = Prefix + "Status.PendingStop";

        /// <summary>Catalog key <c>Pluginz/Status.Disabled</c>.</summary>
        public const string Disabled = Prefix + "Status.Disabled";

        /// <summary>Catalog key <c>Pluginz/Status.Failed</c>.</summary>
        public const string Failed = Prefix + "Status.Failed";

        /// <summary>Catalog key <c>Pluginz/Status.Incompatible</c>.</summary>
        public const string Incompatible = Prefix + "Status.Incompatible";

        /// <summary>Catalog key <c>Pluginz/Status.NotInstalled</c>.</summary>
        public const string NotInstalled = Prefix + "Status.NotInstalled";
    }

    /// <summary>Where a plugin came from.</summary>
    public static class Origin
    {
        /// <summary>Catalog key <c>Pluginz/Origin.NuGet</c>.</summary>
        public const string NuGet = Prefix + "Origin.NuGet";

        /// <summary>Catalog key <c>Pluginz/Origin.NuGetFrom</c>. The text has <c>{0}</c>.</summary>
        public const string NuGetFrom = Prefix + "Origin.NuGetFrom";

        /// <summary>Catalog key <c>Pluginz/Origin.Uploaded</c>.</summary>
        public const string Uploaded = Prefix + "Origin.Uploaded";

        /// <summary>Catalog key <c>Pluginz/Origin.UploadedFrom</c>. The text has <c>{0}</c>.</summary>
        public const string UploadedFrom = Prefix + "Origin.UploadedFrom";

        /// <summary>Catalog key <c>Pluginz/Origin.Folder</c>.</summary>
        public const string Folder = Prefix + "Origin.Folder";
    }

    /// <summary>Toasts and confirmation dialogs.</summary>
    public static class Notice
    {
        /// <summary>Catalog key <c>Pluginz/Notice.Saved</c>.</summary>
        public const string Saved = Prefix + "Notice.Saved";

        /// <summary>Catalog key <c>Pluginz/Notice.Installed</c>. The text has <c>{0}</c>.</summary>
        public const string Installed = Prefix + "Notice.Installed";

        /// <summary>Catalog key <c>Pluginz/Notice.InstalledLater</c>. The text has <c>{0}</c>.</summary>
        public const string InstalledLater = Prefix + "Notice.InstalledLater";

        /// <summary>Catalog key <c>Pluginz/Notice.Enabled</c>. The text has <c>{0}</c>.</summary>
        public const string Enabled = Prefix + "Notice.Enabled";

        /// <summary>Catalog key <c>Pluginz/Notice.EnabledLater</c>. The text has <c>{0}</c>.</summary>
        public const string EnabledLater = Prefix + "Notice.EnabledLater";

        /// <summary>Catalog key <c>Pluginz/Notice.DisabledLater</c>. The text has <c>{0}</c>.</summary>
        public const string DisabledLater = Prefix + "Notice.DisabledLater";

        /// <summary>Catalog key <c>Pluginz/Notice.Disabled</c>. The text has <c>{0}</c>.</summary>
        public const string Disabled = Prefix + "Notice.Disabled";

        /// <summary>Catalog key <c>Pluginz/Notice.UninstallTitle</c>. The text has <c>{0}</c>.</summary>
        public const string UninstallTitle = Prefix + "Notice.UninstallTitle";

        /// <summary>Catalog key <c>Pluginz/Notice.UninstallBody</c>.</summary>
        public const string UninstallBody = Prefix + "Notice.UninstallBody";

        /// <summary>Catalog key <c>Pluginz/Notice.Uninstalled</c>. The text has <c>{0}</c>.</summary>
        public const string Uninstalled = Prefix + "Notice.Uninstalled";

        /// <summary>Catalog key <c>Pluginz/Notice.DeleteTitle</c>. The text has <c>{0}</c>.</summary>
        public const string DeleteTitle = Prefix + "Notice.DeleteTitle";

        /// <summary>Catalog key <c>Pluginz/Notice.DeleteBody</c>.</summary>
        public const string DeleteBody = Prefix + "Notice.DeleteBody";

        /// <summary>Catalog key <c>Pluginz/Notice.Deleted</c>. The text has <c>{0}</c>.</summary>
        public const string Deleted = Prefix + "Notice.Deleted";

        /// <summary>Catalog key <c>Pluginz/Notice.Rescanned</c>.</summary>
        public const string Rescanned = Prefix + "Notice.Rescanned";

        /// <summary>Catalog key <c>Pluginz/Notice.RestartTitle</c>.</summary>
        public const string RestartTitle = Prefix + "Notice.RestartTitle";

        /// <summary>Catalog key <c>Pluginz/Notice.RestartBody</c>.</summary>
        public const string RestartBody = Prefix + "Notice.RestartBody";

        /// <summary>Catalog key <c>Pluginz/Notice.Restart</c>.</summary>
        public const string Restart = Prefix + "Notice.Restart";

        /// <summary>Catalog key <c>Pluginz/Notice.Restarting</c>.</summary>
        public const string Restarting = Prefix + "Notice.Restarting";

        /// <summary>Catalog key <c>Pluginz/Notice.FileTooLarge</c>. The text has <c>{0}</c>.</summary>
        public const string FileTooLarge = Prefix + "Notice.FileTooLarge";

        /// <summary>Catalog key <c>Pluginz/Notice.ChooseArchive</c>.</summary>
        public const string ChooseArchive = Prefix + "Notice.ChooseArchive";

        /// <summary>Catalog key <c>Pluginz/Notice.NuGetOff</c>.</summary>
        public const string NuGetOff = Prefix + "Notice.NuGetOff";

        /// <summary>Catalog key <c>Pluginz/Notice.Added</c>. The text has <c>{0}</c>.</summary>
        public const string Added = Prefix + "Notice.Added";
    }

    /// <summary>The NuGet browse page.</summary>
    public static class Browse
    {
        /// <summary>Catalog key <c>Pluginz/Browse.Title</c>.</summary>
        public const string Title = Prefix + "Browse.Title";

        /// <summary>Catalog key <c>Pluginz/Browse.Intro</c>.</summary>
        public const string Intro = Prefix + "Browse.Intro";

        /// <summary>Catalog key <c>Pluginz/Browse.Back</c>.</summary>
        public const string Back = Prefix + "Browse.Back";

        /// <summary>Catalog key <c>Pluginz/Browse.OffTitle</c>.</summary>
        public const string OffTitle = Prefix + "Browse.OffTitle";

        /// <summary>Catalog key <c>Pluginz/Browse.OffBody</c>.</summary>
        public const string OffBody = Prefix + "Browse.OffBody";

        /// <summary>Catalog key <c>Pluginz/Browse.DeniedTitle</c>.</summary>
        public const string DeniedTitle = Prefix + "Browse.DeniedTitle";

        /// <summary>Catalog key <c>Pluginz/Browse.DeniedBody</c>.</summary>
        public const string DeniedBody = Prefix + "Browse.DeniedBody";

        /// <summary>Catalog key <c>Pluginz/Browse.Search</c>.</summary>
        public const string Search = Prefix + "Browse.Search";

        /// <summary>Catalog key <c>Pluginz/Browse.Prerelease</c>.</summary>
        public const string Prerelease = Prefix + "Browse.Prerelease";

        /// <summary>Catalog key <c>Pluginz/Browse.Updates</c>.</summary>
        public const string Updates = Prefix + "Browse.Updates";

        /// <summary>Catalog key <c>Pluginz/Browse.Failed</c>.</summary>
        public const string Failed = Prefix + "Browse.Failed";

        /// <summary>Catalog key <c>Pluginz/Browse.CurrentTitle</c>.</summary>
        public const string CurrentTitle = Prefix + "Browse.CurrentTitle";

        /// <summary>Catalog key <c>Pluginz/Browse.CurrentBody</c>.</summary>
        public const string CurrentBody = Prefix + "Browse.CurrentBody";

        /// <summary>Catalog key <c>Pluginz/Browse.Installed</c>.</summary>
        public const string Installed = Prefix + "Browse.Installed";

        /// <summary>Catalog key <c>Pluginz/Browse.Latest</c>.</summary>
        public const string Latest = Prefix + "Browse.Latest";

        /// <summary>Catalog key <c>Pluginz/Browse.Updating</c>.</summary>
        public const string Updating = Prefix + "Browse.Updating";

        /// <summary>Catalog key <c>Pluginz/Browse.Update</c>.</summary>
        public const string Update = Prefix + "Browse.Update";

        /// <summary>Catalog key <c>Pluginz/Browse.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "Browse.NoneTitle";

        /// <summary>Catalog key <c>Pluginz/Browse.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "Browse.NoneBody";

        /// <summary>Catalog key <c>Pluginz/Browse.Downloads</c>. The text has <c>{0}</c>.</summary>
        public const string Downloads = Prefix + "Browse.Downloads";

        /// <summary>Catalog key <c>Pluginz/Browse.Installing</c>.</summary>
        public const string Installing = Prefix + "Browse.Installing";

        /// <summary>Catalog key <c>Pluginz/Browse.UpdateFrom</c>. The text has <c>{0}</c>.</summary>
        public const string UpdateFrom = Prefix + "Browse.UpdateFrom";

        /// <summary>Catalog key <c>Pluginz/Browse.Replaced</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string Replaced = Prefix + "Browse.Replaced";

        /// <summary>Catalog key <c>Pluginz/Browse.NotInstalled</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string NotInstalled = Prefix + "Browse.NotInstalled";
    }

    /// <summary>Messages from installing, changing, and reading plugins.</summary>
    public static class Errors
    {
        /// <summary>Catalog key <c>Pluginz/Errors.CannotInstall</c>. The text has <c>{0}</c>.</summary>
        public const string CannotInstall = Prefix + "Errors.CannotInstall";

        /// <summary>Catalog key <c>Pluginz/Errors.AlreadyInstalled</c>. The text has <c>{0}</c>.</summary>
        public const string AlreadyInstalled = Prefix + "Errors.AlreadyInstalled";

        /// <summary>Catalog key <c>Pluginz/Errors.InstallFailed</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string InstallFailed = Prefix + "Errors.InstallFailed";

        /// <summary>Catalog key <c>Pluginz/Errors.NotInstalled</c>. The text has <c>{0}</c>.</summary>
        public const string NotInstalled = Prefix + "Errors.NotInstalled";

        /// <summary>Catalog key <c>Pluginz/Errors.UninstallFirstOne</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string UninstallFirstOne = Prefix + "Errors.UninstallFirstOne";

        /// <summary>Catalog key <c>Pluginz/Errors.UninstallFirstMany</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string UninstallFirstMany = Prefix + "Errors.UninstallFirstMany";

        /// <summary>Catalog key <c>Pluginz/Errors.UninstallFailed</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string UninstallFailed = Prefix + "Errors.UninstallFailed";

        /// <summary>Catalog key <c>Pluginz/Errors.InstallFirst</c>. The text has <c>{0}</c>.</summary>
        public const string InstallFirst = Prefix + "Errors.InstallFirst";

        /// <summary>Catalog key <c>Pluginz/Errors.AlreadyEnabled</c>. The text has <c>{0}</c>.</summary>
        public const string AlreadyEnabled = Prefix + "Errors.AlreadyEnabled";

        /// <summary>Catalog key <c>Pluginz/Errors.NotEnabled</c>. The text has <c>{0}</c>.</summary>
        public const string NotEnabled = Prefix + "Errors.NotEnabled";

        /// <summary>Catalog key <c>Pluginz/Errors.DisableFirstOne</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string DisableFirstOne = Prefix + "Errors.DisableFirstOne";

        /// <summary>Catalog key <c>Pluginz/Errors.DisableFirstMany</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string DisableFirstMany = Prefix + "Errors.DisableFirstMany";

        /// <summary>Catalog key <c>Pluginz/Errors.NameTooLong</c>.</summary>
        public const string NameTooLong = Prefix + "Errors.NameTooLong";

        /// <summary>Catalog key <c>Pluginz/Errors.NotInList</c>.</summary>
        public const string NotInList = Prefix + "Errors.NotInList";

        /// <summary>Catalog key <c>Pluginz/Errors.UninstallBeforeDelete</c>. The text has <c>{0}</c>.</summary>
        public const string UninstallBeforeDelete = Prefix + "Errors.UninstallBeforeDelete";

        /// <summary>Catalog key <c>Pluginz/Errors.StillLoaded</c>. The text has <c>{0}</c>.</summary>
        public const string StillLoaded = Prefix + "Errors.StillLoaded";

        /// <summary>Catalog key <c>Pluginz/Errors.DependsOne</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string DependsOne = Prefix + "Errors.DependsOne";

        /// <summary>Catalog key <c>Pluginz/Errors.DependsMany</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string DependsMany = Prefix + "Errors.DependsMany";

        /// <summary>Catalog key <c>Pluginz/Errors.DeleteFailed</c>. The text has <c>{0}</c>.</summary>
        public const string DeleteFailed = Prefix + "Errors.DeleteFailed";

        /// <summary>Catalog key <c>Pluginz/Errors.NotAvailable</c>. The text has <c>{0}</c>.</summary>
        public const string NotAvailable = Prefix + "Errors.NotAvailable";

        /// <summary>Catalog key <c>Pluginz/Errors.EnableFirst</c>. The text has <c>{0}</c>.</summary>
        public const string EnableFirst = Prefix + "Errors.EnableFirst";

        /// <summary>Catalog key <c>Pluginz/Errors.WrongVersion</c>. The text has <c>{0}</c> and <c>{1}</c> and <c>{2}</c>.</summary>
        public const string WrongVersion = Prefix + "Errors.WrongVersion";

        /// <summary>Catalog key <c>Pluginz/Errors.Needs</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string Needs = Prefix + "Errors.Needs";

        /// <summary>Catalog key <c>Pluginz/Errors.UploadOff</c>.</summary>
        public const string UploadOff = Prefix + "Errors.UploadOff";

        /// <summary>Catalog key <c>Pluginz/Errors.ZipNoManifest</c>. The text has <c>{0}</c>.</summary>
        public const string ZipNoManifest = Prefix + "Errors.ZipNoManifest";

        /// <summary>Catalog key <c>Pluginz/Errors.InvalidZip</c>. The text has <c>{0}</c>.</summary>
        public const string InvalidZip = Prefix + "Errors.InvalidZip";

        /// <summary>Catalog key <c>Pluginz/Errors.ZipTooMany</c>.</summary>
        public const string ZipTooMany = Prefix + "Errors.ZipTooMany";

        /// <summary>Catalog key <c>Pluginz/Errors.UnsafePath</c>. The text has <c>{0}</c>.</summary>
        public const string UnsafePath = Prefix + "Errors.UnsafePath";

        /// <summary>Catalog key <c>Pluginz/Errors.ZipTooLarge</c>.</summary>
        public const string ZipTooLarge = Prefix + "Errors.ZipTooLarge";

        /// <summary>Catalog key <c>Pluginz/Errors.NotUsable</c>. The text has <c>{0}</c>.</summary>
        public const string NotUsable = Prefix + "Errors.NotUsable";

        /// <summary>Catalog key <c>Pluginz/Errors.PrefixDenied</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string PrefixDenied = Prefix + "Errors.PrefixDenied";

        /// <summary>Catalog key <c>Pluginz/Errors.FolderBusy</c>. The text has <c>{0}</c>.</summary>
        public const string FolderBusy = Prefix + "Errors.FolderBusy";

        /// <summary>Catalog key <c>Pluginz/Errors.NoFeed</c>. The text has <c>{0}</c>.</summary>
        public const string NoFeed = Prefix + "Errors.NoFeed";

        /// <summary>Catalog key <c>Pluginz/Errors.BadPackageId</c>.</summary>
        public const string BadPackageId = Prefix + "Errors.BadPackageId";

        /// <summary>Catalog key <c>Pluginz/Errors.BadVersion</c>.</summary>
        public const string BadVersion = Prefix + "Errors.BadVersion";

        /// <summary>Catalog key <c>Pluginz/Errors.PackageMissing</c>. The text has <c>{0}</c>.</summary>
        public const string PackageMissing = Prefix + "Errors.PackageMissing";

        /// <summary>Catalog key <c>Pluginz/Errors.PackageVersionMissing</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string PackageVersionMissing = Prefix + "Errors.PackageVersionMissing";

        /// <summary>Catalog key <c>Pluginz/Errors.PackageTooLarge</c>. The text has <c>{0}</c>.</summary>
        public const string PackageTooLarge = Prefix + "Errors.PackageTooLarge";

        /// <summary>Catalog key <c>Pluginz/Errors.BadPackage</c>. The text has <c>{0}</c>.</summary>
        public const string BadPackage = Prefix + "Errors.BadPackage";

        /// <summary>Catalog key <c>Pluginz/Errors.NoAssemblies</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string NoAssemblies = Prefix + "Errors.NoAssemblies";

        /// <summary>Catalog key <c>Pluginz/Errors.NeedManifest</c>. The text has <c>{0}</c>.</summary>
        public const string NeedManifest = Prefix + "Errors.NeedManifest";

        /// <summary>Catalog key <c>Pluginz/Errors.TooManyDependencies</c>. The text has <c>{0}</c>.</summary>
        public const string TooManyDependencies = Prefix + "Errors.TooManyDependencies";

        /// <summary>Catalog key <c>Pluginz/Errors.DependencyMissing</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string DependencyMissing = Prefix + "Errors.DependencyMissing";

        /// <summary>Catalog key <c>Pluginz/Errors.DependencyFailed</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string DependencyFailed = Prefix + "Errors.DependencyFailed";

        /// <summary>Catalog key <c>Pluginz/Errors.InstallError</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string InstallError = Prefix + "Errors.InstallError";

        /// <summary>Catalog key <c>Pluginz/Errors.BadSystemName</c>.</summary>
        public const string BadSystemName = Prefix + "Errors.BadSystemName";

        /// <summary>Catalog key <c>Pluginz/Errors.FolderMismatch</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string FolderMismatch = Prefix + "Errors.FolderMismatch";

        /// <summary>Catalog key <c>Pluginz/Errors.BadSemVer</c>. The text has <c>{0}</c>.</summary>
        public const string BadSemVer = Prefix + "Errors.BadSemVer";

        /// <summary>Catalog key <c>Pluginz/Errors.BadAssembly</c>.</summary>
        public const string BadAssembly = Prefix + "Errors.BadAssembly";

        /// <summary>Catalog key <c>Pluginz/Errors.AssemblyMissing</c>. The text has <c>{0}</c>.</summary>
        public const string AssemblyMissing = Prefix + "Errors.AssemblyMissing";

        /// <summary>Catalog key <c>Pluginz/Errors.BadHostRange</c>. The text has <c>{0}</c>.</summary>
        public const string BadHostRange = Prefix + "Errors.BadHostRange";

        /// <summary>Catalog key <c>Pluginz/Errors.HostMismatch</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string HostMismatch = Prefix + "Errors.HostMismatch";

        /// <summary>Catalog key <c>Pluginz/Errors.BadDependencyName</c>. The text has <c>{0}</c>.</summary>
        public const string BadDependencyName = Prefix + "Errors.BadDependencyName";

        /// <summary>Catalog key <c>Pluginz/Errors.BadDependencyRange</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string BadDependencyRange = Prefix + "Errors.BadDependencyRange";

        /// <summary>Catalog key <c>Pluginz/Errors.ManifestInvalid</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string ManifestInvalid = Prefix + "Errors.ManifestInvalid";

        /// <summary>Catalog key <c>Pluginz/Errors.ManifestUnreadable</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string ManifestUnreadable = Prefix + "Errors.ManifestUnreadable";

        /// <summary>Catalog key <c>Pluginz/Errors.NoManifest</c>. The text has <c>{0}</c>.</summary>
        public const string NoManifest = Prefix + "Errors.NoManifest";

        /// <summary>Catalog key <c>Pluginz/Errors.ManifestEmpty</c>. The text has <c>{0}</c>.</summary>
        public const string ManifestEmpty = Prefix + "Errors.ManifestEmpty";

        /// <summary>Catalog key <c>Pluginz/Errors.RequiresPlugin</c>. The text has <c>{0}</c>.</summary>
        public const string RequiresPlugin = Prefix + "Errors.RequiresPlugin";

        /// <summary>Catalog key <c>Pluginz/Errors.RequiresVersion</c>. The text has <c>{0}</c> and <c>{1}</c> and <c>{2}</c>.</summary>
        public const string RequiresVersion = Prefix + "Errors.RequiresVersion";

        /// <summary>Catalog key <c>Pluginz/Errors.Circular</c>.</summary>
        public const string Circular = Prefix + "Errors.Circular";

        /// <summary>Catalog key <c>Pluginz/Errors.ConfigureFailed</c>. The text has <c>{0}</c>.</summary>
        public const string ConfigureFailed = Prefix + "Errors.ConfigureFailed";

        /// <summary>Catalog key <c>Pluginz/Errors.LoadFailed</c>. The text has <c>{0}</c>.</summary>
        public const string LoadFailed = Prefix + "Errors.LoadFailed";
    }
}