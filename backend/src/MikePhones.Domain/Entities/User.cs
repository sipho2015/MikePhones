using MikePhones.Domain.Common;
using MikePhones.Domain.Enums;

namespace MikePhones.Domain.Entities;

public class User : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public bool IsActive { get; set; } = true;
}
