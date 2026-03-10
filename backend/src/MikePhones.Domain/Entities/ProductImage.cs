using MikePhones.Domain.Common;

namespace MikePhones.Domain.Entities;

public class ProductImage : EntityBase
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}
