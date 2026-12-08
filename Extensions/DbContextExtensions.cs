using FrontolLicenseApi.Models;
using FrontolLicenseApi.Models.Response;
using FrontolLicenseApi.Services;
using Microsoft.EntityFrameworkCore;

namespace FrontolLicenseApi.Extensions;

public static class DbContextExtensions
{
    extension(ApplicationDbContext ctx)
    {
        public void UpsertLicense(License license)
        {
            if (license.Code.Contains('*')) return;
            var existing = ctx.Licenses.FirstOrDefault(l => l.Code == license.Code);
            if (existing is null) ctx.Licenses.Add(license);
            else
            {
                if (license.Product is not null) existing.Product = license.Product;
                if (license.ExpiredAt is not null) existing.ExpiredAt = license.ExpiredAt;
                if (license.ParentType is not null) existing.ParentType = license.ParentType;
                if (license.ParentCode is not null) existing.ParentCode = license.ParentCode;
            }
        }

        public async Task<DetailLicense?> GetDetailLicense(string code, CancellationToken cancellationToken)
        {
            var licenses = ctx.Licenses.Include(l => l.Product).AsNoTracking();
            var license = await licenses.FirstOrDefaultAsync(l => l.Code == code, cancellationToken);
            if (license is null) return null;
            return await ctx.GetDetailLicense(license, licenses, cancellationToken);
        }

        private async Task<DetailLicense> GetDetailLicense(License license, IQueryable<License> query, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var children = query.Where(l => l.ParentCode == license.Code).AsAsyncEnumerable();

            List<DetailLicense> convertedTo = [], prolongs = [], subscriptions = [];

            await foreach(var child in children)
            {
                var detail = await ctx.GetDetailLicense(child, query, cancellationToken);
                switch (child.ParentType)
                {
                    case License.LicenseRelationshipType.Converted: convertedTo.Add(detail); break;
                    case License.LicenseRelationshipType.Prolong: prolongs.Add(detail); break;
                    case License.LicenseRelationshipType.Subscription: subscriptions.Add(detail); break;
                    default: break;
                }
            }

            return new DetailLicense(
                license.Code,
                license.Product?.DisplayName,
                license.ExpiredAt == new DateOnly(2200, 1, 1) ? null : license.ExpiredAt,
                convertedTo.Count == 0 ? null : convertedTo,
                prolongs.Count == 0 ? null : prolongs,
                subscriptions.Count == 0 ? null : subscriptions);
        }
    }
}
