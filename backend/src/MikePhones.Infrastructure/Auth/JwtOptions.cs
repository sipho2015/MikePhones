namespace MikePhones.Infrastructure.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "MikePhones.Api";
    public string Audience { get; set; } = "MikePhones.Client";
    public string SigningKey { get; set; } = "replace-with-a-strong-signing-key-at-least-32-characters";
    public int ExpiryMinutes { get; set; } = 240;
}
