using Core.MultiLingual;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicFieldDto : FullAuditedEntityDto<Guid>, IEntityDynamicFieldMetadata
{
    public string EntityName { get; set; }
    public string DynamicFieldType { get; set; }

    public string Code { get; set; }

    public string Name { get; set; }
    public string InfoText { get; set; }

    /// <summary>
    /// Enum: Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Grid.ColumnSize
    /// </summary>
    public int ColumnSize { get; set; }

    public bool IsRequired { get; set; }

    public string Configurations { get; set; } = "{}";

    public int Order { get; set; }

    public Guid? ParentId { get; set; }
    public List<EntityDynamicFieldDto> Children { get; set; } = [];

    public List<DynamicFieldOptionDto> DynamicFieldOptions { get; set; } = [];

}
public class DynamicFieldTranslationDto : IObjectTranslation
{
    public string Language { get; set; }

    [StringLength(EntityDynamicFieldConsts.Name_StringLength)]
    public string Name { get; set; }
    [StringLength(EntityDynamicFieldConsts.Description_StringLength)]
    public string InfoText { get; set; }
}

public class DynamicFieldOptionDto
{
    public Guid OptionId { get; set; }

    [StringLength(EntityDynamicFieldConsts.Option_StringLength)]
    public string Option { get; set; }

    public bool IsDeleted { get; set; }

}
public class DynamicFieldOptionTranslationDto : IObjectTranslation
{
    public string Language { get; set; }

    [StringLength(EntityDynamicFieldConsts.Option_StringLength)]
    public string Option { get; set; }
}
