IF DB_ID('MikePhonesDb') IS NULL
BEGIN
    CREATE DATABASE MikePhonesDb;
END
GO

USE MikePhonesDb;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(160) NOT NULL,
        Email NVARCHAR(200) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        Role NVARCHAR(30) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('dbo.Customers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(160) NOT NULL,
        PhoneNumber NVARCHAR(40) NOT NULL,
        Email NVARCHAR(200) NOT NULL UNIQUE,
        DeliveryAddress NVARCHAR(500) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('dbo.Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(120) NOT NULL UNIQUE,
        Slug NVARCHAR(140) NOT NULL UNIQUE,
        Description NVARCHAR(600) NOT NULL DEFAULT '',
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(160) NOT NULL,
        Brand NVARCHAR(120) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        Description NVARCHAR(2000) NOT NULL DEFAULT '',
        StockQuantity INT NOT NULL DEFAULT 0,
        IsFeatured BIT NOT NULL DEFAULT 0,
        PopularityScore INT NOT NULL DEFAULT 0,
        Rating DECIMAL(4,2) NOT NULL DEFAULT 0,
        RatingCount INT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        CategoryId INT NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL,
        CONSTRAINT FK_Products_Categories_CategoryId FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id)
    );
END
GO

IF OBJECT_ID('dbo.ProductImages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductImages
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT NOT NULL,
        ImageUrl NVARCHAR(500) NOT NULL,
        IsPrimary BIT NOT NULL DEFAULT 0,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL,
        CONSTRAINT FK_ProductImages_Products_ProductId FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID('dbo.ProductReviews', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductReviews
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT NOT NULL,
        ReviewerName NVARCHAR(120) NOT NULL,
        Rating INT NOT NULL,
        Comment NVARCHAR(500) NOT NULL DEFAULT '',
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL,
        CONSTRAINT FK_ProductReviews_Products_ProductId FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerId INT NOT NULL,
        CustomerName NVARCHAR(140) NOT NULL,
        CustomerPhone NVARCHAR(40) NOT NULL,
        CustomerEmail NVARCHAR(200) NOT NULL,
        DeliveryAddress NVARCHAR(500) NOT NULL,
        PaymentOption NVARCHAR(30) NOT NULL,
        Status NVARCHAR(30) NOT NULL,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL,
        CONSTRAINT FK_Orders_Customers_CustomerId FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id)
    );
END
GO

IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        TotalPrice DECIMAL(18,2) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL,
        CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
        CONSTRAINT FK_OrderItems_Products_ProductId FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
    );
END
GO

IF OBJECT_ID('dbo.Repairs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Repairs
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(140) NOT NULL,
        CustomerPhone NVARCHAR(40) NOT NULL,
        CustomerEmail NVARCHAR(200) NOT NULL,
        PhoneBrand NVARCHAR(120) NOT NULL,
        PhoneModel NVARCHAR(120) NOT NULL,
        RepairService NVARCHAR(120) NOT NULL,
        IssueDescription NVARCHAR(1200) NOT NULL DEFAULT '',
        PreferredDateUtc DATETIME2 NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT 'New',
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('dbo.PhoneSellRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhoneSellRequests
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(140) NOT NULL,
        CustomerPhone NVARCHAR(40) NOT NULL,
        CustomerEmail NVARCHAR(200) NOT NULL,
        PhoneBrand NVARCHAR(120) NOT NULL,
        PhoneModel NVARCHAR(120) NOT NULL,
        StorageSize NVARCHAR(40) NOT NULL,
        Condition NVARCHAR(30) NOT NULL,
        ExpectedPrice DECIMAL(18,2) NOT NULL,
        ImageUrlsJson NVARCHAR(4000) NOT NULL DEFAULT '[]',
        AdditionalNotes NVARCHAR(1200) NOT NULL DEFAULT '',
        Status NVARCHAR(30) NOT NULL DEFAULT 'New',
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL
    );
END
GO

IF OBJECT_ID('dbo.AdminNotifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AdminNotifications
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(120) NOT NULL,
        Message NVARCHAR(500) NOT NULL,
        Type NVARCHAR(40) NOT NULL,
        IsRead BIT NOT NULL DEFAULT 0,
        ReferenceId INT NULL,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NULL
    );
END
GO
