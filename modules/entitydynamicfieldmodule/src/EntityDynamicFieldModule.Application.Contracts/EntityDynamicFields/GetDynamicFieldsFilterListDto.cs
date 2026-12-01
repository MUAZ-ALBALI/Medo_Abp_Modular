using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace EntityDynamicFieldModule.EntityDynamicFields;

public class GetDynamicFieldsFilterListDto : PagedAndSortedResultRequestDto
{
    public string Filter { get; set; }

    [Required]
    public string EntityName { get; set; }
}

public class ReOrderDynamicFieldDto
{
    [Required]
    public string EntityName { get; set; }

    public List<EntityOrder> ListOrder { get; set; }

    public class EntityOrder
    {
        public Guid Id { get; set; }

        public int Order { get; set; }
    }
}