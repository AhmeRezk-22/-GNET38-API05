namespace E_Commerce.Application.DTOs;

// Bound from appsettings.json "BasketSettings" section — keeps the
// Redis TTL configurable instead of hard-coded in the service.
public class BasketSettings
{
    public const string SectionName = "BasketSettings";

    public int TimeToLiveInDays { get; set; } = 30;
}
