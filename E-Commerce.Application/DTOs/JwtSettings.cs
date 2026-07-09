namespace E_Commerce.Application.DTOs;

// Bound from appsettings.json "JwtSettings" section.
public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int DurationInDays { get; set; } = 1;
}
