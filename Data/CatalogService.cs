using HetalDryFruits.Models;

namespace HetalDryFruits.Data;

/// <summary>
/// Sample catalogue so the pages have something to show.
/// Product names, descriptions and prices are PLACEHOLDERS: replace them with the shop's real data.
/// Later this class is replaced by a database-backed repository (EF Core).
/// </summary>
public class CatalogService
{
    public IReadOnlyList<Category> Categories { get; } = new List<Category>
    {
        new("dry-fruits", "Dry fruits"),
        new("nuts", "Nuts"),
        new("dried-fruits", "Dried fruits"),
        new("healthy-snacks", "Healthy snacks"),
    };

    public IReadOnlyList<Product> Products { get; }

    public CatalogService()
    {
        Products = new List<Product>
        {
            // Dry fruits
            Make("premium-almonds", "Premium Almonds", "dry-fruits", "#EBDDC3", 900),
            Make("whole-cashews", "Whole Cashews", "dry-fruits", "#E9C9A0", 950),
            Make("roasted-pistachios", "Roasted Pistachios", "dry-fruits", "#D9DDB9", 1400),
            Make("walnut-halves", "Walnut Halves", "dry-fruits", "#D8C4A8", 1100),
            Make("salted-cashews", "Salted Cashews", "dry-fruits", "#E2D2B3", 980),
            Make("almond-slivers", "Almond Slivers", "dry-fruits", "#EBDDC3", 1000),
            Make("pistachio-kernels", "Pistachio Kernels", "dry-fruits", "#D9DDB9", 1600),
            Make("mixed-dry-fruits", "Mixed Dry Fruits", "dry-fruits", "#CFBBA0", 1050),

            // Nuts
            Make("hazelnuts", "Hazelnuts", "nuts", "#D8C4A8", 1500),
            Make("pecans", "Pecans", "nuts", "#CFBBA0", 1800),
            Make("brazil-nuts", "Brazil Nuts", "nuts", "#E2D2B3", 1700),
            Make("peanuts", "Peanuts", "nuts", "#E9C9A0", 200),
            Make("macadamias", "Macadamias", "nuts", "#EBDDC3", 2400),
            Make("pine-nuts", "Pine Nuts", "nuts", "#E2D2B3", 3200),
            Make("chestnuts", "Chestnuts", "nuts", "#D8C4A8", 1300),
            Make("mixed-nuts", "Mixed Nuts", "nuts", "#CFBBA0", 1200),

            // Dried fruits
            Make("raisins", "Raisins", "dried-fruits", "#DCC3BE", 450),
            Make("medjool-dates", "Medjool Dates", "dried-fruits", "#CFBBA0", 1200),
            Make("dried-figs", "Dried Figs", "dried-fruits", "#D8C4A8", 1100),
            Make("dried-apricots", "Dried Apricots", "dried-fruits", "#E9C9A0", 800),
            Make("cranberries", "Cranberries", "dried-fruits", "#DCC3BE", 900),
            Make("prunes", "Prunes", "dried-fruits", "#CFBBA0", 750),
            Make("dried-blueberries", "Dried Blueberries", "dried-fruits", "#D5CCD8", 1500),
            Make("dried-mango", "Dried Mango", "dried-fruits", "#E9C9A0", 700),

            // Healthy snacks (placeholders until the shop lists them)
            Make("snack-1", "[Snack 1]", "healthy-snacks", "#D9DDB9", 500),
            Make("snack-2", "[Snack 2]", "healthy-snacks", "#E2D2B3", 500),
            Make("snack-3", "[Snack 3]", "healthy-snacks", "#EBDDC3", 500),
            Make("snack-4", "[Snack 4]", "healthy-snacks", "#D8C4A8", 500),
            Make("snack-5", "[Snack 5]", "healthy-snacks", "#D9DDB9", 500),
            Make("snack-6", "[Snack 6]", "healthy-snacks", "#E2D2B3", 500),
            Make("snack-7", "[Snack 7]", "healthy-snacks", "#EBDDC3", 500),
            Make("snack-8", "[Snack 8]", "healthy-snacks", "#D8C4A8", 500),
        };
    }

    public Category? FindCategory(string? slug) =>
        Categories.FirstOrDefault(c => c.Slug == slug);

    public Product? FindProduct(string? slug) =>
        Products.FirstOrDefault(p => p.Slug == slug);

    public IReadOnlyList<Product> InCategory(string categorySlug) =>
        Products.Where(p => p.CategorySlug == categorySlug).ToList();

    public IReadOnlyList<Product> Bestsellers() =>
        new[] { "premium-almonds", "whole-cashews", "roasted-pistachios", "medjool-dates" }
            .Select(FindProduct)
            .OfType<Product>()
            .ToList();

    // Builds 250 g, 500 g and 1 kg packs from a sample price per kilo.
    private static Product Make(string slug, string name, string category, string tint, decimal pricePerKg)
    {
        static decimal Price(decimal perKg, decimal fraction) =>
            Math.Ceiling(perKg * fraction / 10m) * 10m;

        var variants = new List<ProductVariant>
        {
            new("250g", "250 g", Price(pricePerKg, 0.25m)),
            new("500g", "500 g", Price(pricePerKg, 0.5m)),
            new("1kg", "1 kg", Price(pricePerKg, 1m)),
        };

        return new Product(
            slug,
            name,
            category,
            "[Describe the origin, grade, taste and how this product is sorted and packed.]",
            tint,
            variants);
    }
}
