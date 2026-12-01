using BaseModule.Attachments;
using Microsoft.Extensions.Options;
using Volo.Abp.Reflection;
using Volo.Abp.Settings;

namespace AttachmentModule.Attachments;

public class AttachmentSettingDefinitionProvider : SettingDefinitionProvider
{
    private readonly AttachmentOptions _options;

    public AttachmentSettingDefinitionProvider(IOptions<AttachmentOptions> options)
    {
        _options = options.Value;
    }

    public override void Define(ISettingDefinitionContext context)
    {
        foreach (var definition in _options.GetDefinitions())
        {
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.AcceptFiles, definition.Name),
                    defaultValue: definition.AcceptFiles,
                    isInherited: false,
                    isVisibleToClients: true));

            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.AllowedExtensions, definition.Name),
                    defaultValue: definition.AllowedExtensions,
                    isInherited: false,
                    isVisibleToClients: true));

            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.ItemLimit, definition.Name),
                    defaultValue: definition.ItemLimit.ToString(),
                    isInherited: false,
                    isVisibleToClients: true));

            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.SizeLimit, definition.Name),
                    defaultValue: definition.SizeLimit.ToString(),
                    isInherited: false,
                    isVisibleToClients: true));

            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.CompressImage, definition.Name),
                    defaultValue: "false",
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.AllowWatermark, definition.Name),
                    defaultValue: "false",
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.WatermarkPosition, definition.Name),
                    defaultValue: $"{nameof(WatermarkPosition.Center)}",
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Persentage_Size, definition.Name),
                    defaultValue: null,
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Opacity, definition.Name),
                    defaultValue: "1",
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Margin_X, definition.Name),
                    defaultValue: "0",
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.Watermark_Margin_Y, definition.Name),
                    defaultValue: "0",
                    isInherited: false,
                    isVisibleToClients: true));
            context.Add(
                new SettingDefinition(
                    name: string.Format(AttachmentSettings.AttachmentLimitation.LastStartProcess, definition.Name),
                    defaultValue: null,
                    isInherited: false,
                    isVisibleToClients: true));
        }

        #region SettingsCloudflare

        var properties_SettingsCloudflare = ReflectionHelper.GetPublicConstantsRecursively(typeof(AttachmentSettings.Cloudflare));

        foreach (var prop in properties_SettingsCloudflare)
            context.Add(
                new SettingDefinition(
                    name: prop,
                    defaultValue: prop == AttachmentSettings.Cloudflare.IsEnabled ? "false" : "",
                    isInherited: false,
                    isVisibleToClients: prop == AttachmentSettings.Cloudflare.IsEnabled));

        #endregion SettingsCloudflare
    }
}
