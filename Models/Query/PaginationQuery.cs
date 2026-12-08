using System.ComponentModel.DataAnnotations;

namespace FrontolLicenseApi.Models.Query;

public record PaginationQuery(
    [Range(0, int.MaxValue)] int Page = 0,
    [Range(0, 100)] int PageSize = 100);
