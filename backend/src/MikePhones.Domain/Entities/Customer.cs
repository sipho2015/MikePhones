using MikePhones.Domain.Common;

namespace MikePhones.Domain.Entities;

public class Customer : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
