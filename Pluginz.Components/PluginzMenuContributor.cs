using Heroicsoft.NetForge.Components.Navigation;

namespace Pluginz.Components;

/// <summary>Adds a Plugins link to the host menu.</summary>
public sealed class PluginzMenuContributor : INetForgeMenuContributor
{
    // The shared menu is built once, so this title stays the culture that was current then.
    // The pages themselves follow the request culture.
    private readonly IStringLocalizer T = new LanguagePackLocalizer([]);

    /// <summary>The contributor name passed to <c>AddContributor</c>. The value is <c>Pluginz</c>.</summary>
    public const string ContributorName = "Pluginz";

    /// <summary>The contributor name. The value is <c>Pluginz</c>.</summary>
    public string Name => ContributorName;

    /// <summary>The menu used when the host does not place this contributor. The value is <c>Settings</c>.</summary>
    public string DefaultMenu => "Settings";

    /// <summary>
    /// Adds one Plugins item. It points at <see cref="PluginzRoutes.Plugins"/>, matches that page and the browse page, and uses the collection icon.
    /// </summary>
    /// <param name="group">The menu group that receives the item.</param>
    /// <param name="configure">Adjusts the item after the defaults are set. <see langword="null"/> keeps the title Plugins.</param>
    public void Contribute(INetForgeMenuGroupBuilder group, Action<NetForgeMenuItemOptions>? configure) => group.AddCustom(item =>
    {
        item.Title = T[PluginzStrings.Nav.Plugins];
        item.Url = PluginzRoutes.Plugins;
        item.Icon = "collection";
        item.MatchAll = true;
        item.ActivePaths = [PluginzRoutes.Plugins, PluginzRoutes.Browse];
        configure?.Invoke(item);
    });
}

/// <summary>Places the Pluginz menu contributor on a menu group.</summary>
public static class PluginzMenuExtensions
{
    /// <summary>Adds the Plugins link. The callback can retitle it.</summary>
    /// <param name="group">The menu group.</param>
    /// <param name="configure">Adjusts the item after the defaults are set. <see langword="null"/> keeps the title Plugins.</param>
    /// <returns>The same menu group.</returns>
    public static INetForgeMenuGroupBuilder AddPluginz(
        this INetForgeMenuGroupBuilder group,
        Action<NetForgeMenuItemOptions>? configure = null) =>
        group.AddContributor(PluginzMenuContributor.ContributorName, configure);
}