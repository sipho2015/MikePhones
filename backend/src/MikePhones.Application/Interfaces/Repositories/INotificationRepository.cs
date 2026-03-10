using MikePhones.Domain.Entities;

namespace MikePhones.Application.Interfaces.Repositories;

public interface INotificationRepository
{
    Task AddAsync(AdminNotification notification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminNotification>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
    Task<AdminNotification?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task UpdateAsync(AdminNotification notification, CancellationToken cancellationToken = default);
}
