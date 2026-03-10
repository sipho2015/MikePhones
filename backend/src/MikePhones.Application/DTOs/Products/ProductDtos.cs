using System.ComponentModel.DataAnnotations;

namespace MikePhones.Application.DTOs.Products;

public class ProductFilterRequest
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string SortBy { get; set; } = "popularity";
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public bool InStock { get; set; }
    public bool IsFeatured { get; set; }
    public decimal Rating { get; set; }
    public int RatingCount { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<ProductImageDto> Images { get; set; } = [];
}

public class ProductImageDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}

public class UpsertProductRequest
{
    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Brand { get; set; } = string.Empty;

    [Range(1, 1000000)]
    public decimal Price { get; set; }

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> ImageUrls { get; set; } = [];
}

public class AddProductRatingRequest
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string ReviewerName { get; set; } = string.Empty;
}
