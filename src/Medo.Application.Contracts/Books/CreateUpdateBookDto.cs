using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields;
using Medo.EntityDynamicFields;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Medo.Books;

public class CreateUpdateBookDto : IHasDynamicFields
{
    public string EntityDynamicField_EntityName => DefaultEntityDynamicField.Book;
    public string EntityDynamicField_EntityLocalizationKey => DefaultEntityDynamicField.Book;
    public DynamicFieldValue DynamicFieldValues { get; set; } = [];

    [Required]
    [StringLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Guid AuthorId { get; set; }

    [Required]
    public BookType Type { get; set; } = BookType.Undefined;

    [Required]
    [DataType(DataType.Date)]
    public DateTime PublishDate { get; set; } = DateTime.Now;

    [Required]
    public float Price { get; set; }

    public List<BookTranslationDto> Translations { get; set; } = [];
}

public class BookTranslationDto : IObjectTranslation
{
    [StringLength(2)]
    public string Language { get; set; }

    [StringLength(128)]
    public string Name { get; set; }
}