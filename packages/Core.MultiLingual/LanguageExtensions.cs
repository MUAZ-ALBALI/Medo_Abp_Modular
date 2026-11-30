using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace Core.MultiLingual;

public static class LanguageExtensions
{
    public static async Task<List<LanguageInfo>> GetLanguagesWithoutDefaultAsync(
    this ILanguageProvider languageProvider,
    ISettingProvider settingProvider)
    {
        var defaultLangCode = (await settingProvider.GetOrNullAsync(LocalizationSettingNames.DefaultLanguage)).Split(';')[0];

        var languages = await languageProvider.GetLanguagesAsync();

        return [.. languages.Where(x => x.CultureName != defaultLangCode)];
    }

    public static async Task<LanguageInfo> GetDefaultCultureAsync(
    this ILanguageProvider languageProvider,
    ISettingProvider settingProvider)
    {
        var defaultLangCode = (await settingProvider.GetOrNullAsync(LocalizationSettingNames.DefaultLanguage)).Split(';')[0];

        var languages = await languageProvider.GetLanguagesAsync();

        return languages.FirstOrDefault(x => x.CultureName == defaultLangCode);
    }
}
