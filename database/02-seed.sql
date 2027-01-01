
USE HetalDryFruits;
GO

-- 1. Categories
INSERT INTO dbo.Categories (Slug, Name, SortOrder) VALUES
    ('dry-fruits',     N'Dry Fruits',     1),
    ('nuts',           N'Nuts',           2),
    ('dried-fruits',   N'Dried Fruits',   3),
    ('healthy-snacks', N'Healthy Snacks', 4);
GO

-- 2. Products and pack sizes, loaded from one temporary list.
--    Keep this in a single batch (no GO inside) because @Seed only lives that long.
--    PricePerKg values are PLACEHOLDERS: replace them with the shop's real prices.
DECLARE @Seed TABLE (
    Slug         NVARCHAR(100),
    Name         NVARCHAR(150),
    CategorySlug NVARCHAR(50),
    Tint         NVARCHAR(9),
    PricePerKg   DECIMAL(10,2),
    IsBestseller BIT
);

INSERT INTO @Seed (Slug, Name, CategorySlug, Tint, PricePerKg, IsBestseller) VALUES
    ('cashews',              N'Cashews', 'dry-fruits', '#E9C9A0', 950, 1),
    ('almonds',              N'Almonds', 'dry-fruits', '#EBDDC3', 900, 1),
    ('pistachios',           N'Pistachios', 'dry-fruits', '#D9DDB9', 1400, 1),
    ('walnuts-whole',        N'Walnuts Whole', 'dry-fruits', '#D8C4A8', 800, 0),
    ('walnut-kernels',       N'Walnut Kernels', 'dry-fruits', '#CFBBA0', 1100, 0),
    ('dried-apricots',       N'Dried Apricots', 'dried-fruits', '#E9C9A0', 800, 0),
    ('dried-figs',           N'Dried Figs', 'dried-fruits', '#D8C4A8', 1100, 0),
    ('black-raisins',        N'Black Raisins', 'dried-fruits', '#DCC3BE', 450, 0),
    ('dried-kiwi',           N'Dried Kiwi', 'dried-fruits', '#D9DDB9', 1400, 0),
    ('dried-cranberries',    N'Dried Cranberries', 'dried-fruits', '#DCC3BE', 900, 0),
    ('dried-blueberries',    N'Dried Blueberries', 'dried-fruits', '#D5CCD8', 1500, 0),
    ('kharek-dried-dates',   N'Kharek (Dried Dates)', 'dried-fruits', '#CFBBA0', 1200, 1),
    ('american-pecans',      N'American Pecan Nuts', 'nuts', '#CFBBA0', 1800, 0),
    ('hazelnuts',            N'Hazelnuts', 'nuts', '#D8C4A8', 1500, 0),
    ('macadamia-nuts',       N'Macadamia Nuts', 'nuts', '#EBDDC3', 2400, 0),
    ('breakfast-mix',        N'Breakfast Mix', 'healthy-snacks', '#E2D2B3', 700, 0),
    ('roasted-cashews',      N'Roasted Cashews', 'healthy-snacks', '#E9C9A0', 1000, 0),
    ('roasted-almonds',      N'Roasted Almonds', 'healthy-snacks', '#EBDDC3', 950, 0),
    ('roasted-pistachios',   N'Roasted Pistachios', 'healthy-snacks', '#D9DDB9', 1500, 0);

-- ImageUrl follows one rule: /images/products/<slug>.jpg  (file goes in wwwroot/images/products/)

INSERT INTO dbo.Products (Slug, Name, CategoryId, Description, Tint, ImageUrl, IsBestseller)
SELECT s.Slug, s.Name, c.CategoryId,
       N'[Describe the origin, grade, taste and how this product is sorted and packed.]',
       s.Tint,
       N'/images/products/' + s.Slug + N'.jpg',
       s.IsBestseller
FROM @Seed AS s
JOIN dbo.Categories AS c ON c.Slug = s.CategorySlug;


-- 250 g, 500 g and 1 kg packs (rounded up to the next 10)
INSERT INTO dbo.ProductVariants (ProductId, Slug, Label, Price)
SELECT p.ProductId, v.Slug, v.Label, CEILING(s.PricePerKg * v.Fraction / 10.0) * 10
FROM @Seed AS s
JOIN dbo.Products AS p ON p.Slug = s.Slug
CROSS JOIN (VALUES ('250g', '250 g', 0.25),
                   ('500g', '500 g', 0.50),
                   ('1kg',  '1 kg',  1.00)) AS v (Slug, Label, Fraction);
GO
