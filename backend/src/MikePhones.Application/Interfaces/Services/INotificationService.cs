using MikePhones.Application.DTOs.Notifications;

namespace MikePhones.Application.Interfaces.Services;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
    Task<bool> MarkReadAsync(int id, CancellationToken cancellationToken = default);
}
