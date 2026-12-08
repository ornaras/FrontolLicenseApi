namespace FrontolLicenseApi.Models.Response;

public sealed record DetailLicense(
    string Code, 
    string? ProductName, 
    DateOnly? ExpiresAt,
    IEnumerable<DetailLicense>? ConvertedTo, 
    IEnumerable<DetailLicense>? Prolongs,
    IEnumerable<DetailLicense>? Subscriptions);
