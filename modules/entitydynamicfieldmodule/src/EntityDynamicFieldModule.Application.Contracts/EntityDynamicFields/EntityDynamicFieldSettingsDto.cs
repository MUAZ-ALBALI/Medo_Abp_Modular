using System;
using System.ComponentModel.DataAnnotations;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class EntityDynamicFieldSettingsDto
{
    [Required]
    public string EntityName { get; set; }
    public string EntityLocalizationKey { get; set; }

    public bool IsEnabled { get; set; }

    [Range(0, 100)]
    public int AllowedFieldsCount { get; set; }
}
