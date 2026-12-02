using Core.MultiLingual;
using Medo.Books;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Localization;
namespace Medo.Web.Pages.Books;

public class CreateModalModel : MedoPageModel
{
    [BindProperty]
    public CreateUpdateBookDto Book { get; set; }
    public List<SelectListItem> Authors { get; set; } = new();
    private readonly IBookAppService _bookAppService;
    private readonly ILanguageProvider _languageProvider;

    public CreateModalModel(IBookAppService bookAppService, ILanguageProvider languageProvider)
    {
        _bookAppService = bookAppService;
        _languageProvider = languageProvider;
    }

    public async Task OnGetAsync()
    {
        await LoadAuthorsAsync();
        Book = new CreateUpdateBookDto
        {
            AuthorId = Authors.FirstOrDefault()?.Value is { } authorId ? Guid.Parse(authorId) : Guid.Empty
        };

        #region Translations

        var languages = await _languageProvider.GetLanguagesWithoutDefaultAsync(SettingProvider);
        languages.ForEach(language =>
        {
            Book.Translations.Add(new()
            {
                Language = language.CultureName
            });
        });

        #endregion
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _bookAppService.CreateAsync(Book);
        return NoContent();
    }

    private async Task LoadAuthorsAsync()
    {
        var authors = await _bookAppService.GetAuthorLookupAsync();
        Authors = authors.Items.Select(author => new SelectListItem(author.Name, author.Id.ToString())).ToList();
    }
}
