using Core.MultiLingual;
using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;

namespace Medo.Books;

public class Book : AuditedAggregateRoot<Guid>, IMultiLingualObject<BookTranslation>
{
    public string Name { get; set; }

    public Guid AuthorId { get; set; }

    public BookType Type { get; set; }

    public DateTime PublishDate { get; set; }

    public float Price { get; set; }

    public List<BookTranslation> Translations { get; set; } = [];

    public string GetTranslatedProp(string name, string lang = null)
    {
        return this.GetTranslatedProp<Book, BookTranslation>(name, lang);
    }
}

public class BookTranslation : IObjectTranslation
{
    public string Language { get; set; }
    public string Name { get; set; }
}