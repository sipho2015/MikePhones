using MikePhones.Application.Common;
using MikePhones.Application.DTOs.Products;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Domain.Entities;

namespace MikePhones.Application.Services;

public class ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : IProductService
{
    public async Task<PagedResult<ProductDto>> SearchAsync(ProductFilterRequest filter, CancellationToken cancellationToken = default)
    {
        filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize is < 1 or > 100 ? 12 : filter.PageSize;

        var (products, totalCount) = await productRepository.SearchAsync(filter, cancellationToken);

        return new PagedResult<ProductDto>
        {
            Items = products.Select(Map).ToList(),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<IReadOnlyList<ProductDto>> GetFeaturedAsync(int count, CancellationToken cancellationToken = default)
    {
        var safeCount = count is < 1 or > 24 ? 8 : count;
        var products = await productRepository.GetFeaturedAsync(safeCount, cancellationToken);
        return products.Select(Map).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : Map(product);
    }

    public async Task<ProductDto> CreateAsync(UpsertProductRequest request, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category not found.");

        var product = new Product
        {
            Name = request.Name.Trim(),
            Brand = request.Brand.Trim(),
            Price = request.Price,
            Description = request.Description.Trim(),
            StockQuantity = request.StockQuantity,
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            CategoryId = category.Id,
            PopularityScore = request.IsFeatured ? 120 : 40,
            Images = BuildImages(request.ImageUrls)
        };

        await productRepository.AddAsync(product, cancellationToken);
        var created = await productRepository.GetByIdAsync(product.Id, cancellationToken) ?? product;
        return Map(created);
    }

    public async Task<bool> UpdateAsync(int id, UpsertProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        var category = await categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category is null)
        {
            throw new InvalidOperationException("Category not found.");
        }

        product.Name = request.Name.Trim();
        product.Brand = request.Brand.Trim();
        product.Price = request.Price;
        product.Description = request.Description.Trim();
        product.StockQuantity = request.StockQuantity;
        product.IsFeatured = request.IsFeatured;
        product.IsActive = request.IsActive;
        product.CategoryId = request.CategoryId;
        product.UpdatedAtUtc = DateTime.UtcNow;
        product.Images = BuildImages(request.ImageUrls);

        await productRepository.UpdateAsync(product, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        await productRepository.DeleteAsync(product, cancellationToken);
        return true;
    }

    public async Task<bool> AddRatingAsync(int id, AddProductRatingRequest request, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        product.Reviews.Add(new ProductReview
        {
            ProductId = product.Id,
            ReviewerName = request.ReviewerName.Trim(),
            Rating = request.Rating,
            Comment = request.Comment.Trim()
        });

        var runningTotal = (product.Rating * product.RatingCount) + request.Rating;
        product.RatingCount += 1;
        product.Rating = Math.Round(runningTotal / product.RatingCount, 2, MidpointRounding.AwayFromZero);
        product.PopularityScore += 2;
        product.UpdatedAtUtc = DateTime.UtcNow;

        await productRepository.UpdateAsync(product, cancellationToken);
        return true;
    }

    private static List<ProductImage> BuildImages(IEnumerable<string> imageUrls)
    {
        var cleanUrls = imageUrls
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (cleanUrls.Count == 0)
        {
            cleanUrls.Add("https://images.pexels.com/photos/607812/pexels-photo-607812.jpeg");
        }

        return cleanUrls
            .Select((url, index) => new ProductImage
            {
                ImageUrl = url,
                IsPrimary = index == 0
            })
            .ToList();
    }

    private static ProductDto Map(Product product) =>
        new()
        {
            Id = product.Id,
            Name = product.Name,
            Brand = product.Brand,
            Price = product.Price,
            Description = product.Description,
            StockQuantity = product.StockQuantity,
            InStock = product.StockQuantity > 0,
            IsFeatured = product.IsFeatured,
            Rating = product.Rating,
            RatingCount = product.RatingCount,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            Images = product.Images
                .Select(x => new ProductImageDto
                {
                    Id = x.Id,
                    ImageUrl = x.ImageUrl,
                    IsPrimary = x.IsPrimary
                })
                .ToList()
        };
}
