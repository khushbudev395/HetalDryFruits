using HetalDryFruits.Data;
using HetalDryFruits.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HetalDryFruits.Pages;

public class IndexModel : PageModel
{
    private const int PerPage = 4;
    private readonly CatalogService _catalog;

    public IndexModel(CatalogService catalog) => _catalog = catalog;

    public IReadOnlyList<Category> Categories => _catalog.Categories;
    public Category ActiveCategory { get; private set; } = null!;
    public IReadOnlyList<Product> Shelf { get; private set; } = [];
    public IReadOnlyList<Product> Bestsellers { get; private set; } = [];

    public int PageNumber { get; private set; }
    public int From { get; private set; }
    public int To { get; private set; }
    public int Total { get; private set; }

    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => To < Total;

    // Example addresses:  /                      -> first category, first 4 products
    //                     /?category=nuts&p=2    -> Nuts, products 5 to 8
    public void OnGet(string? category, int p = 1)
    {
        ActiveCategory = _catalog.FindCategory(category) ?? _catalog.Categories[0];

        var all = _catalog.InCategory(ActiveCategory.Slug);
        Total = all.Count;

        var lastPage = Math.Max(1, (int)Math.Ceiling(Total / (double)PerPage));
        PageNumber = Math.Clamp(p, 1, lastPage);

        var skip = (PageNumber - 1) * PerPage;
        Shelf = all.Skip(skip).Take(PerPage).ToList();

        From = Total == 0 ? 0 : skip + 1;
        To = skip + Shelf.Count;

        Bestsellers = _catalog.Bestsellers();
    }
}
