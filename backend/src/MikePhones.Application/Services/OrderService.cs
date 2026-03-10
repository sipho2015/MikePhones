using MikePhones.Application.DTOs.Orders;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Domain.Entities;
using MikePhones.Domain.Enums;

namespace MikePhones.Application.Services;

public class OrderService(
    IOrderRepository orderRepository,
    ICustomerRepository customerRepository,
    IProductRepository productRepository) : IOrderService
{
    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<PaymentOption>(request.PaymentOption, true, out var paymentOption))
        {
            throw new InvalidOperationException("Unsupported payment option.");
        }

        var customer = await customerRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (customer is null)
        {
            customer = new Customer
            {
                FullName = request.CustomerName.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                Email = request.Email.Trim(),
                DeliveryAddress = request.DeliveryAddress.Trim()
            };

            await customerRepository.AddAsync(customer, cancellationToken);
        }
        else
        {
            customer.FullName = request.CustomerName.Trim();
            customer.PhoneNumber = request.PhoneNumber.Trim();
            customer.DeliveryAddress = request.DeliveryAddress.Trim();
            customer.UpdatedAtUtc = DateTime.UtcNow;
            await customerRepository.UpdateAsync(customer, cancellationToken);
        }

        var order = new Order
        {
            CustomerId = customer.Id,
            CustomerName = request.CustomerName.Trim(),
            CustomerPhone = request.PhoneNumber.Trim(),
            CustomerEmail = request.Email.Trim(),
            DeliveryAddress = request.DeliveryAddress.Trim(),
            PaymentOption = paymentOption
        };

        foreach (var item in request.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"Product {item.ProductId} not found.");

            if (product.StockQuantity < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for {product.Name}.");
            }

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * item.Quantity
            };

            product.StockQuantity -= item.Quantity;
            product.PopularityScore += item.Quantity;
            product.UpdatedAtUtc = DateTime.UtcNow;
            await productRepository.UpdateAsync(product, cancellationToken);

            order.Items.Add(orderItem);
            order.TotalAmount += orderItem.TotalPrice;
        }

        await orderRepository.AddAsync(order, cancellationToken);

        var created = await orderRepository.GetByIdAsync(order.Id, cancellationToken) ?? order;
        return Map(created);
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        return orders.Select(Map).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : Map(order);
    }

    public async Task<bool> UpdateStatusAsync(int id, string status, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return false;
        }

        if (!Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
        {
            throw new InvalidOperationException("Unsupported order status.");
        }

        order.Status = parsedStatus;
        order.UpdatedAtUtc = DateTime.UtcNow;
        await orderRepository.UpdateAsync(order, cancellationToken);

        return true;
    }

    private static OrderDto Map(Order order) =>
        new()
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            CustomerEmail = order.CustomerEmail,
            DeliveryAddress = order.DeliveryAddress,
            PaymentOption = order.PaymentOption.ToString(),
            Status = order.Status.ToString(),
            TotalAmount = order.TotalAmount,
            CreatedAtUtc = order.CreatedAtUtc,
            Items = order.Items.Select(x => new OrderItemDto
            {
                ProductId = x.ProductId,
                ProductName = x.Product?.Name ?? string.Empty,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TotalPrice = x.TotalPrice
            }).ToList()
        };
}
