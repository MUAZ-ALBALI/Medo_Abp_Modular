# EntityDynamicFieldModule: Installation and Usage Guide

The `EntityDynamicFieldModule` lets you add configurable dynamic fields to any entity's form without changing its database schema. All dynamic field values are stored in the entity's `ExtraProperties` column.

## Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Integration Guide](#integration-guide)
  - [1. Add module references](#add-module-references)
  - [2. Implement `IHasDynamicFields` on your DTO](#implement-ihasdynamicfields-on-your-dto)
  - [3. Register the entity definition](#register-the-entity-definition)
  - [4. Enable the entity in Settings](#enable-the-entity-in-settings)
  - [5. Render the form on the Create/Edit page](#render-the-form-on-the-createedit-page)
  - [6. Validate and persist values in your application service](#validate-and-persist-values-in-your-application-service)
  - [7. Load values when editing](#load-values-when-editing)
- [Configuring Fields](#configuring-fields)
- [Supported Field Types](#supported-field-types)
- [Roadmap and Contribution Ideas](#roadmap-and-contribution-ideas)

## Overview 

- Entity Dynamic Field settings
![Entity Dynamic Field settings](entityDynamicField-settings.png)

- Entity Dynamic Field list and build-in field types
![Entity Dynamic Field list](entityDynamicField-list.png)

- Entity Dynamic Field feature
![Entity Dynamic Field feature](features.png)

- Entity Dynamic Field properties are stored in the ExtraProperties column in DB
![Entity Dynamic Field feature](entity-dynamic-field-feature.png)

## Prerequisites

- Add `EntityDynamicFieldModule` to your solution.

## Integration Guide

Follow these steps to enable dynamic fields on an entity's Create/Update pages.

### 1. Add module references

Each layer of your project must reference the matching layer of the `EntityDynamicFieldModule` and declare the dependency on it. Add a `ProjectReference` in the `.csproj` file and a `[DependsOn]` attribute on the module class of each layer:

| Your project | Reference | `[DependsOn]` |
|---|---|---|
| `Domain` | `EntityDynamicFieldModule.Domain` | `typeof(EntityDynamicFieldDomainModule)` |
| `Application` | `EntityDynamicFieldModule.Application` | `typeof(EntityDynamicFieldApplicationModule)` |
| `Web` | `EntityDynamicFieldModule.Web` | `typeof(EntityDynamicFieldWebModule)` |
| `other layers` | `EntityDynamicFieldModule.*` | `typeof(EntityDynamicField*Module)` |

Only add the layers your project actually uses. Domain references Domain, Application references Application, and so on. Never reference a different layer.

**1. Add the `ProjectReference`** (example for the `Domain` project):

```xml
<ItemGroup>
    <ProjectReference Include="../../modules/entitydynamicfieldmodule/src/EntityDynamicFieldModule.Domain/EntityDynamicFieldModule.Domain.csproj" />
</ItemGroup>
```

**2. Add `[DependsOn]` to the module class** (example for the `Domain` project):

```csharp
[DependsOn(
    typeof(EntityDynamicFieldModuleDomainModule)
    // ...your other module dependencies
)]
public class MyProjectApplicationModule : AbpModule
{
}
```

> **Note:** Adjust the paths and module class names to match your solution structure. Keep your existing `[DependsOn]` entries and only append the new one.

### 2. Implement `IHasDynamicFields` on your DTO

```csharp
public class YourEntityDto : IHasDynamicFields
{
    // ...
}
```

The interface automatically adds the following properties to your DTO:

- `EntityDynamicField_EntityName`
- `EntityDynamicField_EntityLocalizationKey`

### 3. Register the entity definition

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

### 4. Enable the entity in Settings

Go to **Administration → Settings → Entity Dynamic Fields Settings** and enable the entity.

### 5. Render the form on the Create/Edit page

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

### 6. Validate and persist values in your application service

In `CreateAsync` and `UpdateAsync`, validate the input and store the values on the entity:

```csharp
await _entityDynamicFieldValidator.ValidateValuesAsync(input);
{yourEntity}.SetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName, input.DynamicFieldValues);
```

### 7. Load values when editing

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