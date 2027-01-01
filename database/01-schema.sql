
-- DEVELOPMENT ONLY: start from a clean slate so this script can be re-run.
-- (Later we replace this with proper migrations. Never keep a DROP like this for a live shop.)
USE master;
GO

IF DB_ID('HetalDryFruits') IS NOT NULL
BEGIN
    ALTER DATABASE HetalDryFruits SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HetalDryFruits;
END
GO

CREATE DATABASE HetalDryFruits;
GO

USE HetalDryFruits;
GO

CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Slug       NVARCHAR(50)  NOT NULL UNIQUE,
    Name       NVARCHAR(100) NOT NULL,
    SortOrder  INT           NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Products (
    ProductId    INT IDENTITY(1,1) PRIMARY KEY,
    Slug         NVARCHAR(100) NOT NULL UNIQUE,
    Name         NVARCHAR(150) NOT NULL,
    CategoryId   INT           NOT NULL REFERENCES dbo.Categories(CategoryId),
    Description  NVARCHAR(MAX) NOT NULL,
    Tint         NVARCHAR(9)   NOT NULL,   -- placeholder colour, shown when ImageUrl is empty
    ImageUrl     NVARCHAR(300) NULL,       -- web path of the photo, e.g. /images/products/almonds.jpg
    IsBestseller BIT           NOT NULL DEFAULT 0,
    IsActive     BIT           NOT NULL DEFAULT 1
);
GO

CREATE TABLE dbo.ProductVariants (
    VariantId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT           NOT NULL REFERENCES dbo.Products(ProductId),
    Slug      NVARCHAR(20)  NOT NULL,
    Label     NVARCHAR(30)  NOT NULL,
    Price     DECIMAL(10,2) NOT NULL,
    CONSTRAINT UQ_ProductVariants UNIQUE (ProductId, Slug)
);
GO
