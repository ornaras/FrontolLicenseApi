using FrontolLicenseApi.Extensions;
using FrontolLicenseApi.Models;
using FrontolLicenseApi.Models.Query;
using FrontolLicenseApi.Models.Response;
using FrontolLicenseApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.RegularExpressions;

namespace FrontolLicenseApi.Controllers;

[ApiController]
[Route("licenses")]
public sealed partial class LicensesController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<AllLicensesResponseItem>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/json")]
    public async Task<ActionResult<PagedResult<AllLicensesResponseItem>>> GetAllLicenses(
        [FromQuery] GetAllLicensesQuery query, 
        ApplicationDbContext db, 
        CancellationToken cancellationToken)
    {
        IQueryable<License> licenses = db.Licenses.Include(l => l.Product).AsNoTracking();
        if (query.ProductIds is { Length: > 0 } productIds)
            licenses = licenses.Where(l => l.Product != null && productIds.Contains(l.Product.Id));
        var filteredCount = await licenses.CountAsync(cancellationToken);
        licenses = licenses.Skip(query.Page * query.PageSize).Take(query.PageSize);

        var list = new List<AllLicensesResponseItem>(query.PageSize);
        await foreach (var license in licenses.AsAsyncEnumerable())
            list.Add(new AllLicensesResponseItem(license.Code, license.Product?.Id, license.ExpiredAt, license.ParentCode));

        return Ok(new PagedResult<AllLicensesResponseItem>(
            Items: list, Page: query.Page, PageSize: query.PageSize, FilteredCount: filteredCount,
            TotalCount: await db.Licenses.AsNoTracking().CountAsync(cancellationToken)));
    }

    [HttpGet("{code:regex(^([[A-Za-z0-9]]{{5}}-){{3}}[[A-Za-z0-9]]{{5}}$)}")]
    [ProducesResponseType<DetailLicense>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/json")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DetailLicense>> GetByCode(
        string code,
        ApplicationDbContext db,
        CancellationToken cancellationToken)
    {
        var result = await db.GetDetailLicense(code, cancellationToken);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("products")]
    [ProducesResponseType<PagedResult<AllFrontolProductsResponseItem>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/json")]
    public async Task<ActionResult<PagedResult<AllFrontolProductsResponseItem>>> GetAllFrontolProducts(
        [FromQuery] PaginationQuery query,
        ApplicationDbContext db,
        CancellationToken cancellationToken)
    {
        var items = new List<AllFrontolProductsResponseItem>(query.PageSize);
        var products = db.Products.AsTracking();
        var totalCount = await products.CountAsync(cancellationToken);

        products = products.Skip(query.Page * query.PageSize).Take(query.PageSize);
        await foreach (var product in products.AsAsyncEnumerable())
            items.Add(new AllFrontolProductsResponseItem(product.Id, product.DisplayName));

        return Ok(new PagedResult<AllFrontolProductsResponseItem>
            (items, totalCount, totalCount, query.Page, query.PageSize));
    }

    [HttpPost("planfix")]
    [Consumes("multipart/form-data")]
    [Produces("text/html")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> QueryPlanfix(
        [FromForm] string taskDescription,
        ApplicationDbContext db, 
        CancellationToken cancellationToken)
    {
        var matches = LicenseCodeRegex().Matches(taskDescription);
        if (matches.Count == 0) return NoContent();
        var builder = new StringBuilder(Constants.Locales.LicenseInfoHeader);
        foreach(var licenseCode in matches.Select(l => l.Value))
        {
            var item = Constants.Locales.LicenseInfoItem;
            item = item.Replace("{Code}", licenseCode);

            var license = await db.Licenses.FirstOrDefaultAsync(l => l.Code == licenseCode, cancellationToken);
            item = item.Replace("{ExpiredAt}", license?.ExpiredAt?.ToString("dd/MM/yyyy") ?? "-");

            if (license is null) item = item.Replace("{Status}", Constants.Locales.LicenseStatusNotFound);
            else if (license.ExpiredAt is null || license.ExpiredAt.Value > DateOnly.FromDateTime(DateTime.Today))
                item = item.Replace("{Status}", Constants.Locales.LicenseStatusHealthy);
            else item = item.Replace("{Status}", Constants.Locales.LicenseStatusExpired);

            builder.Append(item);
        }
        return Content(builder.ToString(), "text/html; charset=utf-8");
    }

    [GeneratedRegex(@"([A-Za-z0-9]{5}-){3}[A-Za-z0-9]{5}")]
    private static partial Regex LicenseCodeRegex();
}
