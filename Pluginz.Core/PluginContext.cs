namespace Pluginz;

/// <summary>What a plugin knows about itself and the host while it configures services.</summary>
public class PluginContext
{
    /// <summary>Creates a context from a plugin snapshot and the host's configuration and paths.</summary>
    /// <param name="plugin">The plugin this context describes. Later changes in the registry are not copied here.</param>
    /// <param name="configuration">The host configuration.</param>
    /// <param name="contentRootPath">The host content root.</param>
    /// <param name="environmentName">The host environment name, such as Development or Production.</param>
    /// <param name="dataRoot">The root under which this plugin's writable data folder is created.</param>
    public PluginContext(
        PluginInfo plugin,
        IConfiguration configuration,
        string contentRootPath,
        string environmentName,
        string dataRoot)
    {
        Plugin = plugin;
        Configuration = configuration;
        ContentRootPath = contentRootPath;
        EnvironmentName = environmentName;
        DataRoot = dataRoot;
    }

    internal string DataRoot { get; }

    /// <summary>A snapshot of this plugin's manifest and state when the context was created.</summary>
    public PluginInfo Plugin { get; }

    /// <summary>The plugin's system name, taken from <see cref="Plugin"/>.</summary>
    public string SystemName => Plugin.SystemName;

    /// <summary>The host configuration.</summary>
    public IConfiguration Configuration { get; }

    /// <summary>The host configuration section <c>Plugins:{SystemName}</c>. Use it for the plugin's own settings.</summary>
    public IConfigurationSection Section => Configuration.GetSection($"Plugins:{SystemName}");

    /// <summary>The host content root.</summary>
    public string ContentRootPath { get; }

    /// <summary>The host environment name.</summary>
    public string EnvironmentName { get; }

    /// <summary><see langword="true"/> when <see cref="EnvironmentName"/> equals <c>Development</c>, ignoring case.</summary>
    public bool IsDevelopment => string.Equals(EnvironmentName, "Development", StringComparison.OrdinalIgnoreCase);

    /// <summary>The folder the plugin was discovered in. Treat it as read-only.</summary>
    public string DirectoryPath => Plugin.DirectoryPath;

    /// <summary>
    /// A writable folder that belongs to this plugin and survives updates and uninstalls. It is created the first
    /// time you read this property.
    /// </summary>
    public string DataPath
    {
        get
        {
            string path = Path.Combine(DataRoot, "data", SystemName);
            Directory.CreateDirectory(path);
            return path;
        }
    }
}

/// <summary>A <see cref="PluginContext"/> that also exposes the host's built service provider.</summary>
public sealed class PluginRuntimeContext : PluginContext
{
    /// <summary>Copies the plugin snapshot and stores the host service provider.</summary>
    /// <param name="context">The snapshot and paths to copy.</param>
    /// <param name="services">The host's built service provider.</param>
    public PluginRuntimeContext(PluginContext context, IServiceProvider services)
        : base(context.Plugin, context.Configuration, context.ContentRootPath, context.EnvironmentName, context.DataRoot)
    {
        Services = services;
    }

    /// <summary>The host's service provider. Create a scope before resolving scoped services.</summary>
    public IServiceProvider Services { get; }
}