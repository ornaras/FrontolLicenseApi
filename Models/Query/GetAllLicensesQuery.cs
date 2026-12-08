namespace FrontolLicenseApi.Models.Query;

public sealed record GetAllLicensesQuery(
    int Page = 0, int PageSize = 100, string[]? ProductIds = null) 
    : PaginationQuery(Page, PageSize);
