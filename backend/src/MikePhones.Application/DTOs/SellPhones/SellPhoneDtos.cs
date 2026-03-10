using System.ComponentModel.DataAnnotations;

namespace MikePhones.Application.DTOs.SellPhones;

public class CreatePhoneSellRequestDto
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
    [MaxLength(40)]
    public string StorageSize { get; set; } = string.Empty;

    [Required]
    public string Condition { get; set; } = "Good";

    [Range(1, 1000000)]
    public decimal ExpectedPrice { get; set; }

    public List<string> ImageUrls { get; set; } = [];

    [MaxLength(1200)]
    public string AdditionalNotes { get; set; } = string.Empty;
}

public class PhoneSellRequestDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string PhoneBrand { get; set; } = string.Empty;
    public string PhoneModel { get; set; } = string.Empty;
    public string StorageSize { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public decimal ExpectedPrice { get; set; }
    public List<string> ImageUrls { get; set; } = [];
    public string AdditionalNotes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class UpdatePhoneSellStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
