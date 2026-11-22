namespace Pluginz.State;

/// <summary>The content of the state file. It records what administrators decided, not what a plugin declares.</summary>
public sealed class PluginStateDocument
{
    /// <summary>One entry per system name. The comparison ignores case. A file that is read back is given that comparer again.</summary>
    public Dictionary<string, PluginState> Plugins { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Returns the state for a plugin, creating an empty one when the name is new.</summary>
    /// <param name="systemName">The system name. The lookup ignores case.</param>
    /// <returns>The existing or new state. A new state is not installed and not enabled.</returns>
    public PluginState GetOrAdd(string systemName)
    {
        if (!Plugins.TryGetValue(systemName, out var state))
        {
            state = new PluginState();
            Plugins[systemName] = state;
        }

        return state;
    }
}

/// <summary>What is recorded for one plugin.</summary>
public sealed class PluginState
{
    /// <summary><see langword="true"/> after a successful install. Uninstall sets it back to <see langword="false"/>.</summary>
    public bool Installed { get; set; }

    /// <summary><see langword="true"/> when the installed plugin should load at the next start. Install turns it on. Uninstall and disable turn it off.</summary>
    public bool Enabled { get; set; }

    /// <summary>The manifest version recorded at install.</summary>
    public string? InstalledVersion { get; set; }

    /// <summary>When the plugin was installed, in UTC.</summary>
    public DateTime? InstalledUtc { get; set; }

    /// <summary>An override for the manifest's friendly name.</summary>
    public string? FriendlyName { get; set; }

    /// <summary>An override for the manifest's display order.</summary>
    public int? DisplayOrder { get; set; }

    /// <summary>An override for the manifest's tenants. Null means use the manifest. Empty means every tenant.</summary>
    public List<string>? Tenants { get; set; }

    /// <summary>An override for the manifest's roles. Null means use the manifest. Empty means every role.</summary>
    public List<string>? Roles { get; set; }
}