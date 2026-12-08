namespace FrontolLicenseApi.Models.Response;

public sealed record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int FilteredCount, int Page, int PageSize);
