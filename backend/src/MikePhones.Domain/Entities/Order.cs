using MikePhones.Domain.Common;
using MikePhones.Domain.Enums;

namespace MikePhones.Domain.Entities;

public class Order : EntityBase
{
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public PaymentOption PaymentOption { get; set; } = PaymentOption.CashOnDelivery;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
