using System.Globalization;

namespace Core.MultiLingual;

public static class MultiLingualObjectExtensions
{
    private const int MaxCultureFallbackDepth = 5;

    private static TTranslation GetTranslationBasedOnCulturalRecursive<TMultiLingual, TTranslation>(
        this TMultiLingual multiLingual, CultureInfo culture, int currentDepth)
        where TMultiLingual : IMultiLingualObject<TTranslation>
        where TTranslation : class, IObjectTranslation
    {
        if (culture == null ||
            culture.Name.IsNullOrWhiteSpace() ||
            multiLingual.Translations.IsNullOrEmpty() ||
            currentDepth > MaxCultureFallbackDepth)
        {
            return null;
        }

        var translation = multiLingual.Translations.FirstOrDefault(pt => pt.Language.Equals(culture.Name, StringComparison.OrdinalIgnoreCase));
        return translation ?? multiLingual.GetTranslationBasedOnCulturalRecursive<TMultiLingual, TTranslation>(culture.Parent, currentDepth + 1);
    }

    public static string GetTranslatedProp<TMultiLingual, TTranslation>(this TMultiLingual multiLingual, string name, string lang = null)
        where TMultiLingual : IMultiLingualObject<TTranslation>
        where TTranslation : class, IObjectTranslation
    {
        string val = null;

        if (multiLingual == null)
            throw new ArgumentNullException(nameof(multiLingual));

        if (multiLingual.Translations.IsNullOrEmpty())
            return (string)multiLingual.GetType().GetProperty(name).GetValue(multiLingual, null);

        var translation = multiLingual.Translations.FirstOrDefault(pt => pt.Language == lang);
        if (translation != null)
            val = (string)translation.GetType().GetProperty(name).GetValue(translation, null);

        if (string.IsNullOrWhiteSpace(val))
        {
            translation = multiLingual.GetTranslationBasedOnCulturalRecursive<TMultiLingual, TTranslation>(new CultureInfo(lang).Parent, 0);
            if (translation != null)
                val = (string)translation.GetType().GetProperty(name).GetValue(translation, null);
        }

        if (string.IsNullOrWhiteSpace(val))
            val = (string)multiLingual.GetType().GetProperty(name).GetValue(multiLingual, null);

        return val;
    }

    public static async Task<TTranslation> FindTranslationAsync<TMultiLingual, TTranslation>(
    this TMultiLingual multiLingual,
    string culture = null,
    bool fallbackToParentCultures = true)
    where TMultiLingual : IMultiLingualObject<TTranslation>
    where TTranslation : class, IObjectTranslation
    {
        culture ??= CultureInfo.CurrentUICulture.Name;

        if (multiLingual.Translations.IsNullOrEmpty())
        {
            return null;
        }

        var translation = multiLingual.Translations.FirstOrDefault(pt => pt.Language == culture);
        if (translation != null)
        {
            return translation;
        }

        if (fallbackToParentCultures)
        {
            translation = multiLingual.GetTranslationBasedOnCulturalRecursive<TMultiLingual, TTranslation>(new CultureInfo(culture).Parent, 0);

            if (translation != null)
            {
                return translation;
            }
        }

        return await Task.FromResult<TTranslation>(null);
    }
}
