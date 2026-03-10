using MikePhones.Domain.Common;
using MikePhones.Domain.Enums;

namespace MikePhones.Domain.Entities;

public class RepairRequest : EntityBase
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string PhoneBrand { get; set; } = string.Empty;
    public string PhoneModel { get; set; } = string.Empty;
    public string RepairService { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public DateTime? PreferredDateUtc { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.New;
}
