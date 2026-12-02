# How To Install and Use The EntityDynamicFieldModule?

After adding the `EntityDynamicFieldModule` to your solution and let your Modules deppends on it,
then you can use it to add dynamic fields to your entities.

* Follow these steps to add dynamic fields to your `Create/Update page`:
	1. inhirit `IHasDynamicFields` to your Dto => `{your class}Dto : IHasDynamicFields`
	2. `EntityDynamicField_EntityName` and `EntityDynamicField_EntityLocalizationKey` properties will be automatically added to your Dto by the `IHasDynamicFields` interface.
	3. `EntityDynamicField_EntityName` and `EntityDynamicField_EntityLocalizationKey` must be registerd in your `Application.Contracts` module, in the `ConfigureServices` method:
	```csharp
		Configure<EntityDynamicFieldOptions>(options =>
        {
            options.AddOrUpdateDefinition(
                new EntityDynamicFieldDefinition(
                    name: {*** EntityDynamicField_EntityName value ***},
                    localizationKey: {*** EntityDynamicField_EntityLocalizationKey value ***},
                    multiTenancySides: MultiTenancySides.Both/Host/Tenant  based on the Entity inhirits IMultiTenant or not
                    order: *1*
                    ));
        });
	```
	4. Now, in the Setting Page under the `Entity Dynamic Fields Settings` tab, you can `Enable/Disable` it.
	5. In your Create page, add the following code to your Create method:
	```csharp
		@(await Component.InvokeAsync<EntityDynamicFieldModule.Web.Components.EntityDynamicFieldsForm.EntityDynamicFieldsFormViewComponent>(
		new
		{
			entityName = Model.{your ViewModel}.EntityDynamicFieldName,
			entityId = Model.Id.ToString(),
			prefix = nameof(Model.{your ViewModel}),
			DynamicFieldValues = Model.{your ViewModel}.DynamicFieldValues
		}))
	````
	6. in your AppService on `CreateAsync` / `UpdateAsync` you must add following:
	```csharp
		await _entityDynamicFieldValidator.ValidateValuesAsync(input);
        {your Entity}.SetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName, input.DynamicFieldValues);
	````
	7. Finally, on Get for Edit you must add following:
	```csharp
        result.DynamicFieldValues = DynamicFieldValue.GetDynamicFieldValueProperty(entity, []);
	````

### At the End:	all your Dynamic fields will be stored inside the `ExtraProperties` column in DB

## How to Improve this Module:
* Look at //TODO: comments and handle them
* you can Create new Field Types and register them in the Module, current `DynamicFieldTypeOptions` are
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
	````
* you can implement an `ViewComponent` to display the fields for Details page
* you  can implement a way to filter Entity by any fields
* you can add apility to chose if this field can be displayed for customer or it is Admin only
* you can add apility to chose if this field can be displayed in the List page or Not
