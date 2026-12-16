using EntityDynamicFieldModule.EntityDynamicFields;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Riok.Mapperly.Abstractions;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Volo.Abp.Mapperly;

namespace EntityDynamicFieldModule;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class EntityDynamicFieldMapper : MapperBase<EntityDynamicField, EntityDynamicFieldDto>
{
    public override partial EntityDynamicFieldDto Map(EntityDynamicField source);
    public override partial void Map(EntityDynamicField source, EntityDynamicFieldDto destination);

    private readonly DynamicFieldOptionMapper _dynamicFieldOptionMapper;
    public EntityDynamicFieldMapper(DynamicFieldOptionMapper dynamicFieldOptionMapper)
    {
        _dynamicFieldOptionMapper = dynamicFieldOptionMapper;
    }
    public override void AfterMap(EntityDynamicField source, EntityDynamicFieldDto destination)
    {
        destination.Name = source.GetTranslatedProp(nameof(EntityDynamicField.Name), CultureInfo.CurrentCulture.Name);
        destination.InfoText = source.GetTranslatedProp(nameof(EntityDynamicField.InfoText), CultureInfo.CurrentCulture.Name);

        if (!source.DynamicFieldOptions.IsNullOrEmpty())
            for (int i = 0; i < source.DynamicFieldOptions.Count; i++)
                _dynamicFieldOptionMapper.AfterMap(source.DynamicFieldOptions[i], destination.DynamicFieldOptions[i]);

        // The generated mapper maps nested Children, but AfterMap only runs for the top object,
        // so translate the children (and their children) here.
        if (source.Children != null && destination.Children != null)
        {
            var sourceChildren = source.Children.ToList();
            for (int i = 0; i < sourceChildren.Count && i < destination.Children.Count; i++)
                AfterMap(sourceChildren[i], destination.Children[i]);
        }
    }
}

#region CreateUpdateDto

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class EntityDynamicFieldCreateUpdateMapper : MapperBase<EntityDynamicField, DynamicFieldCreateUpdateDto>
{
    public override partial DynamicFieldCreateUpdateDto Map(EntityDynamicField source);
    public override partial void Map(EntityDynamicField source, DynamicFieldCreateUpdateDto destination);

    public override void AfterMap(EntityDynamicField source, DynamicFieldCreateUpdateDto destination)
    {
        destination.Configurations = JToken.Parse(source.Configurations ?? "{}").ToString(Formatting.Indented);
    }
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class EntityDynamicFieldCreateUpdateReverseMapper : MapperBase<DynamicFieldCreateUpdateDto, EntityDynamicField>
{

    public override partial EntityDynamicField Map(DynamicFieldCreateUpdateDto source);
    public override partial void Map(DynamicFieldCreateUpdateDto source, EntityDynamicField destination);

    public override void AfterMap(DynamicFieldCreateUpdateDto source, EntityDynamicField destination)
    {
        destination.Configurations = JToken.Parse(source.Configurations ?? "{}").ToString(Formatting.None);
    }
}

#endregion

#region Translation

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldTranslationMapper : MapperBase<DynamicFieldTranslation, DynamicFieldTranslationDto>
{
    public override partial DynamicFieldTranslationDto Map(DynamicFieldTranslation source);
    public override partial void Map(DynamicFieldTranslation source, DynamicFieldTranslationDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldTranslationReverseMapper : MapperBase<DynamicFieldTranslationDto, DynamicFieldTranslation>
{
    public override partial DynamicFieldTranslation Map(DynamicFieldTranslationDto source);
    public override partial void Map(DynamicFieldTranslationDto source, DynamicFieldTranslation destination);
}

#endregion

#region Option

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldOptionMapper : MapperBase<DynamicFieldOption, DynamicFieldOptionDto>
{
    public override partial DynamicFieldOptionDto Map(DynamicFieldOption source);
    public override partial void Map(DynamicFieldOption source, DynamicFieldOptionDto destination);

    public override void AfterMap(DynamicFieldOption source, DynamicFieldOptionDto destination)
    {
        destination.Option = source.GetTranslatedProp(nameof(DynamicFieldOption.Option), CultureInfo.CurrentCulture.Name);
    }
}

#region Option CreateUpdateDto

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldOptionCreateUpdateMapper : MapperBase<DynamicFieldOption, DynamicFieldOptionCreateUpdateDto>
{
    public override partial DynamicFieldOptionCreateUpdateDto Map(DynamicFieldOption source);
    public override partial void Map(DynamicFieldOption source, DynamicFieldOptionCreateUpdateDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldOptionCreateUpdateReverseMapper : MapperBase<DynamicFieldOptionCreateUpdateDto, DynamicFieldOption>
{
    public override partial DynamicFieldOption Map(DynamicFieldOptionCreateUpdateDto source);
    public override partial void Map(DynamicFieldOptionCreateUpdateDto source, DynamicFieldOption destination);
}

#endregion

#region Option Translation

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldOptionTranslationMapper : MapperBase<DynamicFieldOptionTranslation, DynamicFieldOptionTranslationDto>
{
    public override partial DynamicFieldOptionTranslationDto Map(DynamicFieldOptionTranslation source);
    public override partial void Map(DynamicFieldOptionTranslation source, DynamicFieldOptionTranslationDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DynamicFieldOptionTranslationReverseMapper : MapperBase<DynamicFieldOptionTranslationDto, DynamicFieldOptionTranslation>
{
    public override partial DynamicFieldOptionTranslation Map(DynamicFieldOptionTranslationDto source);
    public override partial void Map(DynamicFieldOptionTranslationDto source, DynamicFieldOptionTranslation destination);
}

#endregion

#endregion