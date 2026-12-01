using System.Globalization;
using Localize;
using Pluginz.Localization;
using Pluginz.Tests.Support;

namespace Pluginz.Tests;

public class LocalizationTests
{
    [Fact]
    public void Invariant_pack_has_english_for_every_key()
    {
        var pack = new LanguagePackInvariant().LocalizedStrings;
        var keys = typeof(PluginzStrings)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string) && field.Name != "Prefix")
            .Select(field => (string)field.GetRawConstantValue()!);

        foreach (string key in keys)
        {
            Assert.True(pack.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), key);
        }
    }

    [Fact]
    public void Culture_packs_translate_every_invariant_key()
    {
        var invariant = new LanguagePackInvariant().LocalizedStrings;
        string[] cultures =
        [
            "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
            "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
        ];

        var packs = typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type != typeof(LanguagePackInvariant) && type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        Assert.Equal(cultures.OrderBy(culture => culture, StringComparer.Ordinal), packs.Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal));

        foreach (var pack in packs)
        {
            Assert.Equal(invariant.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), $"{pack.CultureCode} {key}");
                Assert.Equal(english.Contains("{0}", StringComparison.Ordinal), value!.Contains("{0}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{1}", StringComparison.Ordinal), value.Contains("{1}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{2}", StringComparison.Ordinal), value.Contains("{2}", StringComparison.Ordinal));
            }
        }

        Assert.NotEqual(invariant[PluginzStrings.Common.Save], Pack("fr-FR")[PluginzStrings.Common.Save]);
        Assert.NotEqual(Pack("fr-FR")[PluginzStrings.Common.Save], Pack("fr-CA")[PluginzStrings.Common.Save]);
        Assert.NotEqual(Pack("de-DE")[PluginzStrings.Nav.Plugins], Pack("de-AT")[PluginzStrings.Nav.Plugins]);
        Assert.NotEqual(Pack("es-ES")[PluginzStrings.List.AddFile], Pack("es-MX")[PluginzStrings.List.AddFile]);
        Assert.NotEqual(Pack("pt-BR")[PluginzStrings.Common.Save], Pack("pt-PT")[PluginzStrings.Common.Save]);
        Assert.NotEqual(Pack("zh-Hans")[PluginzStrings.Nav.Plugins], Pack("zh-Hant")[PluginzStrings.Nav.Plugins]);
    }

    [Fact]
    public async Task A_request_culture_translates_a_service_message()
    {
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
        try
        {
            using var host = TestHost.Create();
            var missing = await host.Manager.InstallAsync("Nope");

            Assert.Equal(ResultStatus.NotFound, missing.Status);
            Assert.Equal(Pack("fr-FR")[PluginzStrings.Errors.NotInList], Assert.Single(missing.Errors));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static IDictionary<string, string> Pack(string culture) =>
        typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .Single(pack => pack.CultureCode == culture)
            .LocalizedStrings;
}