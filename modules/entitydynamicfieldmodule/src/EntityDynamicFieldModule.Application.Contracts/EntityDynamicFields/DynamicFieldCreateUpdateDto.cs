using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class DynamicFieldCreateUpdateDto : IEntityDynamicFieldMetadata
{
    public Guid Id { get; set; }

    [Required]
    public string EntityName { get; set; }

    [Required]
    public string DynamicFieldType { get; set; }

    [Required]
    [StringLength(EntityDynamicFieldConsts.Name_StringLength), RegularExpression("^[a-zA-Z0-9_]*$")]
    public string Code { get; set; }

    [Required]
    [StringLength(EntityDynamicFieldConsts.Name_StringLength)]
    public string Name { get; set; }
    [StringLength(EntityDynamicFieldConsts.Description_StringLength)]
    public string InfoText { get; set; }

    /// <summary>
    /// Enum: Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Grid.ColumnSize
    /// </summary>
    public int ColumnSize { get; set; }

    public bool IsRequired { get; set; }

    public string Configurations { get; set; } = "{}";

    public int Order { get; set; }

    public Guid? ParentId { get; set; }

    public List<DynamicFieldTranslationDto> Translations { get; set; } = [];
}

public class DynamicFieldOptionCreateUpdateDto
{
    public Guid OptionId { get; set; }

    [Required]
    [StringLength(EntityDynamicFieldConsts.Option_StringLength)]
    public string Option { get; set; }

    public List<DynamicFieldOptionTranslationDto> Translations { get; set; } = [];
}
