using Core.MultiLingual;
using EntityDynamicFieldModule.EntityDynamicFields;
using Medo.Authors;
using Medo.Permissions;
using Medo.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Distributed;
using MiniExcelLibs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Caching;
using Volo.Abp.Content;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Localization;

namespace Medo.Books;

[Authorize(MedoPermissions.Books.Default)]
public class BookAppService : ApplicationService, IBookAppService
{
    private readonly IRepository<Book, Guid> _repository;
    private readonly IRepository<Author, Guid> _authorRepository;
    private readonly IDistributedCache<BookExcelDownloadTokenCacheItem, string> _excelDownloadTokenCache;
    private readonly ILanguageProvider _languageProvider;
    private readonly IEntityDynamicFieldValidator _entityDynamicFieldValidator;

    public BookAppService(
        IRepository<Book, Guid> repository,
        IRepository<Author, Guid> authorRepository,
        IDistributedCache<BookExcelDownloadTokenCacheItem, string> excelDownloadTokenCache,
        ILanguageProvider languageProvider,
        IEntityDynamicFieldValidator entityDynamicFieldValidator)
    {
        _repository = repository;
        _authorRepository = authorRepository;
        _excelDownloadTokenCache = excelDownloadTokenCache;
        _languageProvider = languageProvider;
        _entityDynamicFieldValidator = entityDynamicFieldValidator;
    }

    public async Task<BookDto> GetAsync(Guid id)
    {
        var book = await _repository.GetAsync(id);
        var bookDto = ObjectMapper.Map<Book, BookDto>(book);
        await SetAuthorNamesAsync(new[] { bookDto });
        return bookDto;
    }

    public async Task<PagedResultDto<BookDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable
            .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "Name" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var books = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var bookDtos = ObjectMapper.Map<List<Book>, List<BookDto>>(books);
        await SetAuthorNamesAsync(bookDtos);

        return new PagedResultDto<BookDto>(
            totalCount,
            bookDtos
        );
    }

    public async Task<ListResultDto<AuthorLookupDto>> GetAuthorLookupAsync()
    {
        var authors = await _authorRepository.GetListAsync();

        return new ListResultDto<AuthorLookupDto>(
            authors
                .OrderBy(author => author.Name)
                .Select(author => new AuthorLookupDto { Id = author.Id, Name = author.Name })
                .ToList()
        );
    }

    [Authorize(MedoPermissions.Books.Create)]
    public async Task<BookDto> CreateAsync(CreateUpdateBookDto input)
    {
        var book = ObjectMapper.Map<CreateUpdateBookDto, Book>(input);

        //Validate Values of DynamicFieldValues then Set the Values
        await _entityDynamicFieldValidator.ValidateValuesAsync(input);
        book.SetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName, input.DynamicFieldValues);

        await _repository.InsertAsync(book);
        return ObjectMapper.Map<Book, BookDto>(book);
    }

    public async Task<CreateUpdateBookDto> GetForEditAsync(Guid id)
    {
        var entity = await _repository.GetAsync(id);

        var result = ObjectMapper.Map<Book, CreateUpdateBookDto>(entity);

        //set DynamicFieldValues
        result.DynamicFieldValues = DynamicFieldValue.GetDynamicFieldValueProperty(entity, []);

        var languages = await _languageProvider.GetLanguagesWithoutDefaultAsync(SettingProvider);
        languages.ForEach(language =>
        {
            if (!result.Translations.Any(x => x.Language == language.CultureName))
                result.Translations.Add(new() { Language = language.CultureName });
        });

        return result;
    }

    [Authorize(MedoPermissions.Books.Edit)]
    public async Task<BookDto> UpdateAsync(Guid id, CreateUpdateBookDto input)
    {
        var book = await _repository.GetAsync(id);
        ObjectMapper.Map(input, book);

        //Validate Values of DynamicFieldValues then Set the Values
        await _entityDynamicFieldValidator.ValidateValuesAsync(input);
        book.SetProperty(EntityDynamicFieldConsts.DynamicFieldValues_PropName, input.DynamicFieldValues);

        await _repository.UpdateAsync(book);
        return ObjectMapper.Map<Book, BookDto>(book);
    }

    private async Task SetAuthorNamesAsync(IReadOnlyCollection<BookDto> books)
    {
        if (books.Count == 0)
        {
            return;
        }

        var authorIds = books.Select(book => book.AuthorId).Distinct().ToList();
        var authors = await _authorRepository.GetListAsync(author => authorIds.Contains(author.Id));
        var authorLookup = authors.ToDictionary(author => author.Id, author => author.Name);

        foreach (var book in books)
        {
            book.AuthorName = authorLookup.GetValueOrDefault(book.AuthorId) ?? string.Empty;
        }
    }

    [Authorize(MedoPermissions.Books.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    [AllowAnonymous]
    public async Task<IRemoteStreamContent> GetListAsExcelFileAsync(BookExcelDownloadDto input)
    {
        var downloadToken = await _excelDownloadTokenCache.GetAsync(input.DownloadToken);
        if (downloadToken == null || input.DownloadToken != downloadToken.Token)
        {
            throw new AbpAuthorizationException("Invalid download token: " + input.DownloadToken);
        }

        var queryable = await _repository.GetQueryableAsync();
        var query = queryable.OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "Name" : input.Sorting);
        var books = await AsyncExecuter.ToListAsync(query);

        var authorIds = books.Select(book => book.AuthorId).Distinct().ToList();
        var authors = await _authorRepository.GetListAsync(author => authorIds.Contains(author.Id));
        var authorLookup = authors.ToDictionary(author => author.Id, author => author.Name);

        var memoryStream = new MemoryStream();
        await memoryStream.SaveAsAsync(books.Select(book => new BookExcelDto
        {
            Name = book.Name,
            AuthorName = authorLookup.GetValueOrDefault(book.AuthorId) ?? string.Empty,
            Type = book.Type,
            PublishDate = book.PublishDate,
            Price = book.Price
        }));
        memoryStream.Seek(0, SeekOrigin.Begin);

        return new RemoteStreamContent(
            memoryStream,
            "Books.xlsx",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        );
    }

    public async Task<DownloadTokenResultDto> GetDownloadTokenAsync()
    {
        var token = GuidGenerator.Create().ToString("N");

        await _excelDownloadTokenCache.SetAsync(
            token,
            new BookExcelDownloadTokenCacheItem { Token = token },
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
            });

        return new DownloadTokenResultDto
        {
            Token = token
        };
    }
}
