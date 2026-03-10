using MikePhones.Application.Security;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;

namespace MikePhones.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            context.Users.Add(new User
            {
                FullName = "Store Administrator",
                Email = "admin@mikephones.com",
                PasswordHash = PasswordHasher.Hash("Admin@12345"),
                Role = UserRole.Admin,
                IsActive = true
            });
        }

        if (!context.Categories.Any())
        {
            context.Categories.AddRange([
                new Category { Name = "Android Phones", Slug = "android-phones", Description = "Latest Android smartphones" },
                new Category { Name = "iPhones", Slug = "iphones", Description = "Apple iPhone devices" },
                new Category { Name = "Laptops", Slug = "laptops", Description = "Portable computers and ultrabooks" },
                new Category { Name = "Accessories", Slug = "accessories", Description = "Chargers, earphones, covers and more" }
            ]);
            await context.SaveChangesAsync();
        }

        var categories = context.Categories.ToDictionary(x => x.Name, x => x.Id);
        var fallbackCategoryId = categories.Values.First();
        int ResolveCategoryId(string categoryName) => categories.TryGetValue(categoryName, out var id) ? id : fallbackCategoryId;

        var seedProducts = new List<Product>
        {
            new()
            {
                Name = "Galaxy S25 Ultra",
                Brand = "Samsung",
                Price = 1299,
                Description = "Flagship Android phone with advanced camera system.",
                StockQuantity = 18,
                IsFeatured = true,
                PopularityScore = 220,
                Rating = 4.8m,
                RatingCount = 26,
                CategoryId = ResolveCategoryId("Android Phones"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/699122/pexels-photo-699122.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "iPhone 17 Pro",
                Brand = "Apple",
                Price = 1499,
                Description = "High-end iPhone with premium finish and long battery life.",
                StockQuantity = 12,
                IsFeatured = true,
                PopularityScore = 260,
                Rating = 4.9m,
                RatingCount = 31,
                CategoryId = ResolveCategoryId("iPhones"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/788946/pexels-photo-788946.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "Google Pixel 10 Pro",
                Brand = "Google",
                Price = 1199,
                Description = "AI-powered Android flagship with pro-level camera performance.",
                StockQuantity = 14,
                IsFeatured = true,
                PopularityScore = 235,
                Rating = 4.8m,
                RatingCount = 21,
                CategoryId = ResolveCategoryId("Android Phones"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/607812/pexels-photo-607812.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "Xiaomi 15 Ultra",
                Brand = "Xiaomi",
                Price = 1099,
                Description = "Powerful performance phone with ultra-fast charging and premium build.",
                StockQuantity = 16,
                IsFeatured = true,
                PopularityScore = 210,
                Rating = 4.7m,
                RatingCount = 17,
                CategoryId = ResolveCategoryId("Android Phones"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/404280/pexels-photo-404280.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "MacBook Air M4",
                Brand = "Apple",
                Price = 1699,
                Description = "Ultra-light laptop with all-day battery and exceptional everyday performance.",
                StockQuantity = 9,
                IsFeatured = true,
                PopularityScore = 245,
                Rating = 4.9m,
                RatingCount = 28,
                CategoryId = ResolveCategoryId("Laptops"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/18105/pexels-photo.jpg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "Dell XPS 14",
                Brand = "Dell",
                Price = 1599,
                Description = "Compact premium laptop built for creators, business, and productivity.",
                StockQuantity = 7,
                IsFeatured = true,
                PopularityScore = 198,
                Rating = 4.7m,
                RatingCount = 13,
                CategoryId = ResolveCategoryId("Laptops"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/374074/pexels-photo-374074.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "Sony WH-1000XM6 Headphones",
                Brand = "Sony",
                Price = 399,
                Description = "Premium noise-cancelling headphones with immersive high-fidelity audio.",
                StockQuantity = 30,
                IsFeatured = true,
                PopularityScore = 190,
                Rating = 4.8m,
                RatingCount = 45,
                CategoryId = ResolveCategoryId("Accessories"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/3394664/pexels-photo-3394664.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "65W Fast Charger",
                Brand = "Anker",
                Price = 39,
                Description = "Universal USB-C fast charger for phones and laptops.",
                StockQuantity = 90,
                IsFeatured = false,
                PopularityScore = 150,
                Rating = 4.6m,
                RatingCount = 14,
                CategoryId = ResolveCategoryId("Accessories"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/4219654/pexels-photo-4219654.jpeg", IsPrimary = true }
                ]
            },
            new()
            {
                Name = "Baseus 20000mAh Power Bank",
                Brand = "Baseus",
                Price = 59,
                Description = "High-capacity power bank with quick charge output for daily travel.",
                StockQuantity = 56,
                IsFeatured = false,
                PopularityScore = 162,
                Rating = 4.6m,
                RatingCount = 19,
                CategoryId = ResolveCategoryId("Accessories"),
                Images =
                [
                    new ProductImage { ImageUrl = "https://images.pexels.com/photos/4526412/pexels-photo-4526412.jpeg", IsPrimary = true }
                ]
            }
        };

        var existingProductNames = context.Products
            .Select(x => x.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missingProducts = seedProducts
            .Where(product => !existingProductNames.Contains(product.Name))
            .ToList();

        if (missingProducts.Count > 0)
        {
            context.Products.AddRange(missingProducts);
        }

        await context.SaveChangesAsync();
    }
}
