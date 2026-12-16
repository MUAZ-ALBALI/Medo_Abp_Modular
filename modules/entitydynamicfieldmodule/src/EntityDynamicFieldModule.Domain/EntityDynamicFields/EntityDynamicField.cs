using BaseModule.Cache;
using Core.MultiLingual;
using EntityDynamicFieldModule.Cache;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicField : FullAuditedAggregateRoot<Guid>, IMultiLingualObject<DynamicFieldTranslation>, IMultiTenant, ICacheableEntity,
    IEntityDynamicFieldMetadata
{
    public string[] CacheKeys =>
    [
        string.Format(EntityDynamicFieldsCacheKey.EntityDynamicFields, EntityName, false),
        string.Format(EntityDynamicFieldsCacheKey.EntityDynamicFields, EntityName, true)
    ];
    public new Guid Id { get; set; }
    public Guid? TenantId { get; set; }

    [Required]
    public string EntityName { get; set; }

    [Required]
    public string DynamicFieldType { get; set; }

    public string Code { get; set; }

    public string Name { get; set; }
    public string InfoText { get; set; }

    /// <summary>
    /// Enum: Volo.Abp.AspNetCore.Mvc.UI.Bootstrap.TagHelpers.Grid.ColumnSize
    /// </summary>
    public int ColumnSize { get; set; }

    public bool IsRequired { get; set; }

    public string Configurations { get; set; }

    public int Order { get; set; }

    public Guid? ParentId { get; set; }
    public virtual ICollection<EntityDynamicField> Children { get; set; } = [];

    public List<DynamicFieldOption> DynamicFieldOptions { get; set; } = [];

    public List<DynamicFieldTranslation> Translations { get; set; } = [];
    public string GetTranslatedProp(string name, string lang = null)
    {
        return this.GetTranslatedProp<EntityDynamicField, DynamicFieldTranslation>(name, lang);
    }
}

public class DynamicFieldTranslation : IObjectTranslation
{
    public string Language { get; set; }

    public string Name { get; set; }
    public string InfoText { get; set; }
}

public class DynamicFieldOption : IMultiLingualObject<DynamicFieldOptionTranslation>
{
    public Guid OptionId { get; set; }
    public bool IsDeleted { get; set; }

    public string Option { get; set; }

    public List<DynamicFieldOptionTranslation> Translations { get; set; } = [];

    public string GetTranslatedProp(string name, string lang = null)
    {
        return this.GetTranslatedProp<DynamicFieldOption, DynamicFieldOptionTranslation>(name, lang);
    }
}

public class DynamicFieldOptionTranslation : IObjectTranslation
{
    public string Language { get; set; }

    public string Option { get; set; }
}