using System.ComponentModel.DataAnnotations;

namespace MikePhones.Application.DTOs.Repairs;

public class CreateRepairRequestDto
{
    [Required]
    [MaxLength(140)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string PhoneBrand { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string PhoneModel { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string RepairService { get; set; } = string.Empty;

    [MaxLength(1200)]
    public string IssueDescription { get; set; } = string.Empty;

    public DateTime? PreferredDateUtc { get; set; }
}

public class RepairRequestDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string PhoneBrand { get; set; } = string.Empty;
    public string PhoneModel { get; set; } = string.Empty;
    public string RepairService { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? PreferredDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class UpdateRepairStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
