using Microsoft.EntityFrameworkCore;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Domain.Entities;
using MikePhones.Infrastructure.Data;

namespace MikePhones.Infrastructure.Repositories;

public class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task AddAsync(AdminNotification notification, CancellationToken cancellationToken = default)
    {
        await context.AdminNotifications.AddAsync(notification, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminNotification>> GetRecentAsync(int count, CancellationToken cancellationToken = default) =>
        await context.AdminNotifications
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<AdminNotification?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.AdminNotifications.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task UpdateAsync(AdminNotification notification, CancellationToken cancellationToken = default)
    {
        context.AdminNotifications.Update(notification);
        await context.SaveChangesAsync(cancellationToken);
    }
}
