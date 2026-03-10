using MikePhones.Domain.Common;
using MikePhones.Domain.Enums;

namespace MikePhones.Domain.Entities;

public class PhoneSellRequest : EntityBase
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string PhoneBrand { get; set; } = string.Empty;
    public string PhoneModel { get; set; } = string.Empty;
    public string StorageSize { get; set; } = string.Empty;
    public PhoneCondition Condition { get; set; } = PhoneCondition.Good;
    public decimal ExpectedPrice { get; set; }
    public string ImageUrlsJson { get; set; } = "[]";
    public string AdditionalNotes { get; set; } = string.Empty;
    public RequestStatus Status { get; set; } = RequestStatus.New;
}
