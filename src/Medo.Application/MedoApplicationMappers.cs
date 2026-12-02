using Medo.Authors;
using Medo.Books;
using Riok.Mapperly.Abstractions;
using System.Globalization;
using Volo.Abp.Mapperly;

namespace Medo;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MedoBookToBookDtoMapper : MapperBase<Book, BookDto>
{
    [MapperIgnoreTarget(nameof(BookDto.AuthorName))]
    public override partial BookDto Map(Book source);

    [MapperIgnoreTarget(nameof(BookDto.AuthorName))]
    public override partial void Map(Book source, BookDto destination);

    public override void AfterMap(Book source, BookDto destination)
    {
        destination.Name = source.GetTranslatedProp(nameof(Book.Name), CultureInfo.CurrentCulture.Name);
    }
}


[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class BookTranslationMapper : MapperBase<BookTranslationDto, BookTranslation>
{
    public override partial BookTranslation Map(BookTranslationDto source);
    public override partial void Map(BookTranslationDto source, BookTranslation destination);
    public partial BookTranslationDto Map(BookTranslation source);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CreateUpdateBookDtoMapper : MapperBase<Book, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(Book source);
    public override partial void Map(Book source, CreateUpdateBookDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MedoCreateUpdateBookDtoToBookMapper : MapperBase<CreateUpdateBookDto, Book>
{
    public override partial Book Map(CreateUpdateBookDto source);

    public override partial void Map(CreateUpdateBookDto source, Book destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MedoAuthorToAuthorDtoMapper : MapperBase<Author, AuthorDto>
{
    public override partial AuthorDto Map(Author source);

    public override partial void Map(Author source, AuthorDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MedoCreateUpdateAuthorDtoToAuthorMapper : MapperBase<CreateUpdateAuthorDto, Author>
{
    public override partial Author Map(CreateUpdateAuthorDto source);

    public override partial void Map(CreateUpdateAuthorDto source, Author destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MedoAuthorToAuthorExcelDtoMapper : MapperBase<Author, AuthorExcelDto>
{
    public override partial AuthorExcelDto Map(Author source);

    public override partial void Map(Author source, AuthorExcelDto destination);
}
