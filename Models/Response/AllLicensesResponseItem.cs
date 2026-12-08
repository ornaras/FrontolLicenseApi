namespace FrontolLicenseApi.Models.Response;

public sealed record AllLicensesResponseItem(
    string Code,
    string? ProductId = null,
    DateOnly? ExpiresAt = null,
    string? ParentCode = null);
