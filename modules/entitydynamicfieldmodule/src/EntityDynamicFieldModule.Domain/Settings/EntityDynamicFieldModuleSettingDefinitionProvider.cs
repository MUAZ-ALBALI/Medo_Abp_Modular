using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.Extensions.Options;
using Volo.Abp.Reflection;
using Volo.Abp.Settings;

namespace EntityDynamicFieldModule.Settings;

public class EntityDynamicFieldModuleSettingDefinitionProvider : SettingDefinitionProvider
{
    private readonly EntityDynamicFieldOptions _options;

    public EntityDynamicFieldModuleSettingDefinitionProvider(IOptions<EntityDynamicFieldOptions> options)
    {
        _options = options.Value;
    }

    public override void Define(ISettingDefinitionContext context)
    {
        var properties_EntityDynamicField = ReflectionHelper.GetPublicConstantsRecursively(typeof(EntityDynamicFieldModuleSettings.Setting));

        foreach (var definition in _options.GetDefinitions())
            foreach (var prop in properties_EntityDynamicField)
                context.Add(
                    new SettingDefinition(
                        name: string.Format(prop, definition.Name),
                        defaultValue: prop == EntityDynamicFieldModuleSettings.Setting.IsEnabled ? "false" : (prop == EntityDynamicFieldModuleSettings.Setting.AllowedFieldsCount ? "0" : ""),
                        isInherited: false,
                        isVisibleToClients: true));
    }
}
