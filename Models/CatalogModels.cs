namespace HetalDryFruits.Models;

public record Category(string Slug, string Name);

/// <summary>One pack size of a product, for example 500 g at a given price.</summary>
public record ProductVariant(string Slug, string Label, decimal Price);

public record Product(
    string Slug,
    string Name,
    string CategorySlug,
    string Description,
    string Tint,
    IReadOnlyList<ProductVariant> Variants)
{
    public decimal FromPrice => Variants.Min(v => v.Price);
}
