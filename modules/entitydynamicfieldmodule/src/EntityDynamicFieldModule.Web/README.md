# EntityDynamicFieldModule: Installation and Usage Guide

The `EntityDynamicFieldModule` lets you add configurable dynamic fields to any entity's form without changing its database schema. All dynamic field values are stored in the entity's `ExtraProperties` column.

## Table of Contents

- [Prerequisites](#prerequisites)
- [Integration Guide](#integration-guide)
  - [1. Implement `IHasDynamicFields` on your DTO](#implement-ihasdynamicfields-on-your-dto)
  - [2. Register the entity definition](#register-the-entity-definition)
  - [3. Enable the entity in Settings](#enable-the-entity-in-settings)
  - [4. Render the form on the Create/Edit page](#render-the-form-on-the-createedit-page)
  - [5. Validate and persist values in your application service](#validate-and-persist-values-in-your-application-service)
  - [6. Load values when editing](#load-values-when-editing)
- [Configuring Fields](#configuring-fields)
- [Supported Field Types](#supported-field-types)
- [Roadmap and Contribution Ideas](#roadmap-and-contribution-ideas)

## Prerequisites

- Add `EntityDynamicFieldModule` to your solution.
- Add the module as a dependency of the modules that use it.

## Integration Guide

Follow these steps to enable dynamic fields on an entity's Create/Update pages.

### 1. Implement `IHasDynamicFields` on your DTO

```csharp
public class YourEntityDto : IHasDynamicFields
{
    // ...
}
```

The interface automatically adds the following properties to your DTO:

- `EntityDynamicField_EntityName`
- `EntityDynamicField_EntityLocalizationKey`

### 2. Register the entity definition

In the `ConfigureServices` method of your `Application.Contracts` module, register the entity using the values of the two properties above:

```csharp
Configure<EntityDynamicFieldOptions>(options =>
{
    options.AddOrUpdateDefinition(
        new EntityDynamicFieldDefinition(
            name: /* EntityDynamicField_EntityName value */,
            localizationKey: /* EntityDynamicField_EntityLocalizationKey value */,
            multiTenancySides: MultiTenancySides.Both, // Host, Tenant or Both
            order: 1
        ));
});
```

> Choose `multiTenancySides` according to whether the entity implements `IMultiTenant`.

### 3. Enable the entity in Settings

Go to **Administration → Settings → Entity Dynamic Fields Settings** and enable the entity.

### 4. Render the form on the Create/Edit page

Add the following view component to your Razor page:

```csharp
@(await Component.InvokeAsync<EntityDynamicFieldModule.Web.Components.EntityDynamicFieldsForm.EntityDynamicFieldsFormViewComponent>(
    new
    {
        entityName = Model.{YourViewModel}.EntityDynamicFieldName,
        entityId = Model.Id.ToString(),
        prefix = nameof(Model.{YourViewModel}),
        DynamicFieldValues = Model.{YourViewModel}.DynamicFieldValues
    }))
```

### 5. Validate and persist values in your application service

In `CreateAsync` and `UpdateAsync`, validate the input and store the values on the entity:

```csharp
await _entityDynamicFieldValidator.ValidateValuesAsync(input);
{yourEntity}.SetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName, input.DynamicFieldValues);
```

### 6. Load values when editing

In the method that retrieves the entity for editing, populate the DTO:

```csharp
result.DynamicFieldValues = DynamicFieldValue.GetDynamicFieldValueProperty(entity, []);
```

## Configuring Fields

1. Navigate to **Administration → Settings → Entity Dynamic Fields Settings** and make sure the entity is enabled.
2. Navigate to **Dynamic Fields** and add new fields to the entity.
3. Open the entity's Create/Edit page. The configured fields will appear in the form.

## Supported Field Types

The following field types are registered by default:

```csharp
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
});
```

You can add custom field types by implementing a provider and registering it in the same way.

## Roadmap and Contribution Ideas

- Resolve the open `//TODO:` comments in the codebase.
- Add a `ViewComponent` to display dynamic fields on Details pages.
- Support filtering entities by dynamic field values.
- Add per-field visibility control (customer-facing vs. admin-only).
- Add per-field control over whether a field appears on List pages.