using MikePhones.Domain.Common;

namespace MikePhones.Domain.Entities;

public class ProductReview : EntityBase
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
