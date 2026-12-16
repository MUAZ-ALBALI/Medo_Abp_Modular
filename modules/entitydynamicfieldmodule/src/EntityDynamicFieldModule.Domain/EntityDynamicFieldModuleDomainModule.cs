using BaseModule;
using BaseModule.Attachments;
using Core.EntityTypeDefinition;
using EntityDynamicFieldModule.EntityDynamicFields;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.CheckBox;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.ColorPicker;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.FileBox;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.NumberBox;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.OptionButtons;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Phone;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Repeater;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.Textarea;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TextBox;
using EntityDynamicFieldModule.EntityDynamicFields.DynamicFieldTypes.TimePicker;
using Volo.Abp.Commercial.SuiteTemplates;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace EntityDynamicFieldModule;

[DependsOn(
    typeof(BaseModuleDomainModule),
    typeof(AbpDddDomainModule),
    typeof(VoloAbpCommercialSuiteTemplatesModule),
    typeof(EntityDynamicFieldModuleDomainSharedModule)
)]
public class EntityDynamicFieldModuleDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureEntityDynamicFieldOptions();
    }

    private void ConfigureEntityDynamicFieldOptions()
    {
        Configure<DynamicFieldTypeOptions>(options =>
        {
            TextBoxDynamicFieldTypeProvider.RegisterType(options, order: 1);
            TextareaDynamicFieldTypeProvider.RegisterType(options, order: 2);
            NumberBoxDynamicFieldTypeProvider.RegisterType(options, order: 3);
            PhoneDynamicFieldTypeProvider.RegisterType(options, order: 4);
            ColorPickerDynamicFieldTypeProvider.RegisterType(options, order: 5);
            TimePickerDynamicFieldTypeProvider.RegisterType(options, order: 6);
            CheckBoxDynamicFieldTypeProvider.RegisterType(options, order: 7);
            OptionButtonsDynamicFieldTypeProvider.RegisterType(options, order: 8);
            FileBoxDynamicFieldTypeProvider.RegisterType(options, order: 9);
            RepeaterDynamicFieldTypeProvider.RegisterType(options, order: 10);
        });

        Configure<AttachmentOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new AttachmentTypeDefinition(
                    name: EntityDynamicFieldsAttachmentOwner.EntityDynamicField_FileBox,
                    localizationKey: "AttachmentOwner.EntityDynamicField_FileBox",
                    order: 6,
                    storeOnHost: false,
                    settingProvider: typeof(EntityDynamicFieldAttachmentSettingProvider),
                    acceptFiles: "",
                    allowedExtensions: ".png,.jpg,.jpeg",
                    itemLimit: 1,
                    sizeLimit: 1024000,
                    createPolicies:
                    [
                        EntityTypeDefinitionWithPolicy.Authorize,
                    ],
                    updatePolicies:
                    [
                        EntityTypeDefinitionWithPolicy.Authorize,
                    ],
                    deletePolicies:
                    [
                        EntityTypeDefinitionWithPolicy.Authorize,
                    ]));

            options.AddOrUpdateDefinition(
                new AttachmentTypeDefinition(
                    name: EntityDynamicFieldsAttachmentOwner.EntityDynamicField_Textarea,
                    localizationKey: "AttachmentOwner.EntityDynamicField_Textarea",
                    order: 7,
                    storeOnHost: false,
                    settingProvider: typeof(EntityDynamicFieldAttachmentSettingProvider),
                    acceptFiles: "",
                    allowedExtensions: ".png,.jpg,.jpeg",
                    itemLimit: 1,
                    sizeLimit: 1024000,
                    createPolicies:
                    [
                        EntityTypeDefinitionWithPolicy.Authorize,
                    ],
                    updatePolicies:
                    [
                        EntityTypeDefinitionWithPolicy.Authorize,
                    ],
                    deletePolicies:
                    [
                        EntityTypeDefinitionWithPolicy.Authorize,
                    ]));

        });
    }
}
