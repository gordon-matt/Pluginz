namespace Pluginz.Localization;

/// <summary>
/// Reads Pluginz strings for the current UI culture.
/// A service passes its <see cref="IServiceProvider"/> so a host catalog wins over the packs.
/// Discovery runs before the container exists, so it passes <see langword="null"/> and reads the packs directly.
/// </summary>
internal static class PluginzText
{
    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    /// <summary>The text for <paramref name="key"/>, formatted when <paramref name="arguments"/> is not empty.</summary>
    public static string Format(IServiceProvider? services, string key, params object[] arguments)
    {
        if (services is null)
        {
            return Packs[key, arguments];
        }

        try
        {
            using var scope = services.CreateScope();
            var localizer = scope.ServiceProvider.GetService<IStringLocalizer>() ?? Packs;
            return localizer[key, arguments];
        }
        catch (InvalidOperationException)
        {
            return Packs[key, arguments];
        }
    }
}