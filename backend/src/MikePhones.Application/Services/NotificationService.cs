using MikePhones.Application.DTOs.Notifications;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;

namespace MikePhones.Application.Services;

public class NotificationService(INotificationRepository notificationRepository) : INotificationService
{
    public async Task<IReadOnlyList<NotificationDto>> GetRecentAsync(int count, CancellationToken cancellationToken = default)
    {
        var safeCount = count is < 1 or > 200 ? 50 : count;
        var notifications = await notificationRepository.GetRecentAsync(safeCount, cancellationToken);

        return notifications.Select(x => new NotificationDto
        {
            Id = x.Id,
            Title = x.Title,
            Message = x.Message,
            Type = x.Type,
            IsRead = x.IsRead,
            ReferenceId = x.ReferenceId,
            CreatedAtUtc = x.CreatedAtUtc
        }).ToList();
    }

    public async Task<bool> MarkReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var notification = await notificationRepository.GetByIdAsync(id, cancellationToken);
        if (notification is null)
        {
            return false;
        }

        notification.IsRead = true;
        notification.UpdatedAtUtc = DateTime.UtcNow;
        await notificationRepository.UpdateAsync(notification, cancellationToken);
        return true;
    }
}
