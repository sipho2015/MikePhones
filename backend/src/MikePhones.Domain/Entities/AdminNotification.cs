using MikePhones.Domain.Common;

namespace MikePhones.Domain.Entities;

public class AdminNotification : EntityBase
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public int? ReferenceId { get; set; }
}
