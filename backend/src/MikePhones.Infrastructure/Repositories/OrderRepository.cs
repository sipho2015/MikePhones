using Microsoft.EntityFrameworkCore;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Domain.Entities;
using MikePhones.Infrastructure.Data;

namespace MikePhones.Infrastructure.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await context.Orders.AddAsync(order, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        context.Orders.Update(order);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default) =>
        await context.Orders.CountAsync(cancellationToken);

    public async Task<decimal> GetRevenueTotalAsync(CancellationToken cancellationToken = default) =>
        await context.Orders.SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;
}
