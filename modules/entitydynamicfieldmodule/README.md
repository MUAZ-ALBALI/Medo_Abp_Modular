# Entity Dynamic Field Module

The Entity Dynamic Field Module adds administrator-configurable fields to existing entity forms without requiring a new database column for each field. It separates **field definitions** from **field values**: definitions are managed by the module, while values are stored with the host entity in ABP's `ExtraProperties`.

This design lets teams evolve data-entry forms through configuration while keeping entity contracts and relational schemas stable. The module provides a management UI, tenant-aware settings, reusable form rendering, type-specific validation, and extension points for additional field types.

## Contents

- [At a glance](#at-a-glance)
- [Architecture](#architecture)
- [Design and capabilities](#design-and-capabilities)
- [Integration guide](#integration-guide)
- [Built-in field types](#built-in-field-types)
- [Adding a custom field type](#adding-a-custom-field-type)
- [Operational considerations](#operational-considerations)
- [Configuring Fields](#configuring-fields)
- [Screenshots](#screenshots)
- [Roadmap and Contribution Ideas](#roadmap-and-contribution-ideas)

## At a glance

| Concern | Module approach |
|---|---|
| Field definitions | Audited `EntityDynamicField` aggregate, stored separately from host entities |
| Field values | Key/value `DynamicFieldValue` stored in the host entity's `ExtraProperties` |
| Form integration | Reusable Razor ViewComponent, added to the host Create/Edit page |
| Validation | Server-side validation of field keys and provider-specific templates and values |
| Tenant support | Tenant-aware field definitions and per-entity enablement/field-count settings |
| Extensibility | Register provider-backed field types and supply a matching Razor form partial |

> **Scope:** The module supplies configuration and form infrastructure. The host application remains responsible for calling validation and persisting values in its application service.

## Architecture

The diagram shows the configuration path and the host-entity data path. Field metadata and submitted values have distinct lifecycles: metadata is managed by this module; values are validated and saved by the host application's service.

![Entity Dynamic Field module architecture](entity-dynamic-field-architecture.svg)

### Module layers

The module follows ABP's layered module structure:

| Layer | Responsibility |
|---|---|
| `Domain.Shared` | Shared contracts, options, field-value model, localization, and constants |
| `Domain` | Field aggregate, repository/validator abstractions and implementation, type providers, and settings definitions |
| `Application.Contracts` | App-service contracts, DTOs, permissions, and remote-service identifiers |
| `Application` | Field-management/settings app services, mapping, and cache invalidation handling |
| `EntityFrameworkCore` | EF Core DbContext/model configuration and repository implementation |
| `HttpApi` / `HttpApi.Client` | HTTP API exposure and client integration |
| `Web` | Administration pages, settings integration, menus, and the reusable form component |

## Design and capabilities

### Metadata is separate from business entities

Each configured field is represented by module metadata: its owning entity name, stable code, display name and help text, field type, required flag, layout width, order, type-specific JSON configuration, and (where applicable) translated labels and options. The metadata is stored in the module's `EntityDynamicField` table, not as columns on the host entity.

Field values use the field `Code` as their dictionary key. The module does not define business-specific properties or database columns on the host entity; it stores the dictionary under the `DynamicFieldValues` key in `ExtraProperties`.

### Validation is enforced on the server

`IEntityDynamicFieldValidator` checks that submitted keys correspond to the current field definitions and delegates template/value checks to the provider registered for each field type. This catches unknown keys, missing configured keys, and invalid field-specific values independently of browser-side form behavior.

The host application's Create and Update services must call `ValidateValuesAsync` before persisting values. The ViewComponent renders inputs; it does not persist or validate the host entity by itself.

### Configuration and tenancy

Applications register which entity types can have dynamic fields using `EntityDynamicFieldOptions`. Settings control whether dynamic fields are enabled for each registered entity and the configured field-count limit. Definitions declare supported tenancy sides; field metadata is tenant-aware, and the settings service applies host/tenant context.

### Efficient metadata reads

The EF Core repository caches field metadata by entity name and returns it in configured order. Entity-change events invalidate the relevant metadata caches so changes made through the management workflow can be reflected on subsequent reads.

### Administration and localization

The Web layer provides the **Dynamic Fields** management pages and an **Entity Dynamic Fields Settings** section. Field names, help text, and option labels support translations. ABP permission definitions protect administration and settings operations; grant the relevant module permissions to the intended administrators.

## Integration guide

The steps below follow the same integration pattern used by the solution's Book feature. Add only the module layers needed by your application; for example, an HTTP API client is not required by a server-rendered application.

### 1. Add project references and ABP module dependencies

Reference the matching module project from the corresponding host layer and add its ABP module to that layer's `[DependsOn]` declaration:

| Host layer | Module project | ABP module |
|---|---|---|
| Domain shared / application contracts | `EntityDynamicFieldModule.Application.Contracts` (which references Domain.Shared) | `EntityDynamicFieldModuleApplicationContractsModule` |
| Domain | `EntityDynamicFieldModule.Domain` | `EntityDynamicFieldModuleDomainModule` |
| Application | `EntityDynamicFieldModule.Application` | `EntityDynamicFieldModuleApplicationModule` |
| Entity Framework Core | `EntityDynamicFieldModule.EntityFrameworkCore` | `EntityDynamicFieldModuleEntityFrameworkCoreModule` |
| HTTP API | `EntityDynamicFieldModule.HttpApi` | `EntityDynamicFieldModuleHttpApiModule` |
| HTTP API client | `EntityDynamicFieldModule.HttpApi.Client` | `EntityDynamicFieldModuleHttpApiClientModule` |
| Web | `EntityDynamicFieldModule.Web` | `EntityDynamicFieldModuleWebModule` |

For example, add the matching project reference (adjust the relative path for your project):

```xml
<ItemGroup>
  <ProjectReference Include="..\..\modules\entitydynamicfieldmodule\src\EntityDynamicFieldModule.Application.Contracts\EntityDynamicFieldModule.Application.Contracts.csproj" />
</ItemGroup>
```

Then add the corresponding module dependency while preserving the host module's existing dependencies:

```csharp
[DependsOn(
    typeof(EntityDynamicFieldModuleApplicationContractsModule)
    // Keep the host module's other dependencies here.
)]
public class MyApplicationContractsModule : AbpModule
{
}
```

### 2. Make the DTO implement `IHasDynamicFields`

Add the interface to the Create/Update input DTO. Use a stable entity name and localization key registered in the next step. Initialize `DynamicFieldValues` so model binding and validation receive a non-null dictionary.

```csharp
using EntityDynamicFieldModule.EntityDynamicFields;

public class CreateUpdateProductDto : IHasDynamicFields
{
    public string EntityDynamicField_EntityName => "Product";
    public string EntityDynamicField_EntityLocalizationKey => "Products:Product";
    public DynamicFieldValue DynamicFieldValues { get; set; } = [];

    // Existing business properties...
}
```

`IHasDynamicFields` defines the entity name, its localization key, and the submitted `DynamicFieldValues` dictionary. The localization key should resolve in the host application's localization resource.

### 3. Register the entity definition

Register the entity once in the host's application-contracts module. The `MultiTenancySides` value determines which side can configure fields for the entity.

```csharp
using EntityDynamicFieldModule.EntityDynamicFields;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;

public class MyApplicationContractsModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<EntityDynamicFieldOptions>(options =>
        {
            options.AddOrUpdateDefinition(new EntityDynamicFieldDefinition(
                name: "Product",
                localizationKey: "Products:Product",
                multiTenancySides: MultiTenancySides.Both,
                order: 1));
        });
    }
}
```

Choose `Host`, `Tenant`, or `Both` to match the entity's ownership and administration model; do not infer this setting solely from the DTO.

### 4. Include the metadata model and apply database migrations

Ensure the host's active EF Core model includes `EntityDynamicFieldModule` and that the module table is included in the application's migrations. When using a shared host DbContext, include the module model configuration in `OnModelCreating`:

```csharp
builder.ConfigureEntityDynamicFieldModule();
```

The module's EF Core module registers its DbContext and repository. Follow the solution's existing DbContext/migration setup so the `EntityDynamicField` table and indexes are created in the intended database. The host entity's existing `ExtraProperties` storage must also be mapped and persisted by its normal ABP entity configuration.

### 5. Enable fields for the entity

In the administration UI, open **Administration → Settings → Entity Dynamic Fields Settings**. Enable **Product** and set its allowed field count. Then open **Dynamic Fields**, select the entity, and create its fields.

The default setting is disabled. A field definition will not be rendered for an entity unless dynamic fields are enabled and at least one field is configured.

### 6. Render the fields on the Create/Edit page

Add the ViewComponent to the host Razor page. Supply the entity name, current entity ID (empty for a new entity), a prefix matching the input model, and existing values for edit forms.

```cshtml
@using EntityDynamicFieldModule.Web.Components.EntityDynamicFieldsForm

@await Component.InvokeAsync(
    typeof(EntityDynamicFieldsFormViewComponent),
    new
    {
        entityName = Model.Product.EntityDynamicField_EntityName,
        entityId = Model.Id.ToString(),
        prefix = nameof(Model.Product),
        dynamicFieldValues = Model.Product.DynamicFieldValues
    })
```

The component returns no content when the entity is disabled or has no configured fields. Otherwise it renders the type-specific partials and adds missing configured keys to the form model.

### 7. Validate and persist values in the application service

Call the validator in both Create and Update paths, then store the dictionary on the host entity. Do not rely on client-side validation as a substitute.

```csharp
await _entityDynamicFieldValidator.ValidateValuesAsync(input);
entity.SetProperty(
    EntityDynamicFieldConsts.DynamicFieldValues_PropName,
    input.DynamicFieldValues);
```

`ValidateValuesAsync` uses the entity name from the DTO to load its configured metadata. It rejects keys that are not configured and requires a dictionary entry for every configured field code; optional fields may have empty values.

### 8. Restore values when editing

When building the DTO for an edit form, read the value dictionary from the entity's `ExtraProperties`:

```csharp
result.DynamicFieldValues =
    DynamicFieldValue.GetDynamicFieldValueProperty(entity, []);
```

This allows the same ViewComponent to render the existing values. The helper also handles values read back as JSON by the serializer.

## Built-in field types

The Domain module registers these field types by default:

| Type | Summary |
|---|---|
| `TextBox` | Single-line text, with length and optional regular-expression constraints |
| `Textarea` | Multi-line text with length configuration and attachment support |
| `NumberBox` | Numeric input with minimum, maximum, and decimal-place constraints |
| `Phone` | Phone input with provider-defined validation and configuration |
| `ColorPicker` | Color input with color-value validation |
| `TimePicker` | Time/date-time input with configured dimensions and bounds |
| `CheckBox` | Boolean input |
| `OptionButtons` | Radio, select, or multi-select options; validates selections against configured options |
| `FileBox` | Attachment input validated against attachment settings |

The specific configuration fields are type-dependent and are exposed by each provider's configuration model. 
`GetConfigurationJsonTemplateAsync` supplies a provider's initial configuration template to the management UI.
- You can add a new custom field types by implementing a provider and registering it in the same way, and add its rendering template under the path Components\EntityDynamicFieldsForm\_***.cshtml.

## Adding a custom field type

A field type is implemented in both the domain and web layers:

1. Implement `IDynamicFieldTypeProvider` (typically by deriving from `DynamicFieldTypeProviderBase`) and define template validation, value validation, and a configuration model.
2. Register a `DynamicFieldTypeDefinition` in `DynamicFieldTypeOptions`, with a unique name, localization key, order, and provider type.
3. Add a Razor partial named `_<RegisteredTypeName>.cshtml` under `Components/EntityDynamicFieldsForm` in the Web layer. The form component resolves this partial by the registered type name.
4. Add localization entries for the type and any user-facing validation messages.

The provider is responsible for server-side validation. A provider registration by itself does not implement the browser input: the matching Razor partial must render the field with the expected `DynamicFieldValues[code]` name so model binding can populate the DTO.

## Operational considerations

- **Stable field codes:** Codes identify values in the host entity's dictionary and are read-only when editing an existing field. Treat them as persisted data keys.
- **Database migration:** Adding or changing configured fields does not add a column to the host entity, but the module's metadata table still requires a database migration.
- **Host service integration:** The host service owns Create/Update persistence and edit-form value loading; omitting these calls can result in values not being validated or saved.
- **Field-definition changes:** Removing or changing a field definition may leave historical keys in existing `ExtraProperties`. Plan data cleanup or compatibility handling when retiring fields.
- **API clients:** The module includes a model-binder provider for dynamic field dictionaries. Ensure the relevant HTTP API module is part of the host API pipeline when accepting these DTOs remotely.
- **Permissions:** Assign the module's management and settings permissions to appropriate administrative roles.

## Configuring Fields

1. Navigate to **Administration → Settings → Entity Dynamic Fields Settings** and make sure the entity is enabled.
2. Navigate to **Dynamic Fields** and add new fields to the entity.
3. Open the entity's Create/Edit page. The configured fields will appear in the form.

## Screenshots

**Entity enablement and field limits**

![Entity Dynamic Fields settings](entityDynamicField-settings.png)

**Field management and built-in field types**

![Dynamic field management list](entityDynamicField-list.png)

**Create/Edit form with configured dynamic field types**

![Dynamic field form integration](features.png)

**Persisted values in the host entity's ExtraProperties**

![Dynamic field values in ExtraProperties](entity-dynamic-field-feature.png)

## Roadmap and Contribution Ideas

- Resolve the open `//TODO:` comments in the codebase.
- Implement a `ViewComponent` to display dynamic fields on Details pages.
- Support filtering entities by dynamic field values.
- Add per-field visibility control (customer-facing vs. admin-only).
- Add per-field control over whether a field appears on List pages.