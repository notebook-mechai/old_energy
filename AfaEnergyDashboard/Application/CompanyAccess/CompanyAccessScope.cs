using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Domain;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.CompanyAccess
{
    public class CompanyAccessScope
    {
        public bool IsUnrestricted { get; set; }
        public List<long> CompanyIds { get; set; } = new();

        public bool AllowsCompany(long? companyId)
        {
            if (IsUnrestricted)
                return true;

            return companyId.HasValue && companyId.Value > 0 && CompanyIds.Contains(companyId.Value);
        }
    }

    public static class CompanyAccessResolver
    {
        public const string AdminRoleName = "مدیر کل سیستم";
        public const string AdminRoleKey = "Afa123456";
        public const string DeniedMessage = "به شرکت این اطلاعات دسترسی ندارید";

        public static async Task<CompanyAccessScope> ResolveAsync(
            AfaEnergyDashboardPostgreDbContext db,
            string userId,
            CancellationToken cancellationToken)
        {
            var scope = new CompanyAccessScope();
            if (string.IsNullOrEmpty(userId))
                return scope;

            if (await IsSystemAdminAsync(db, userId, cancellationToken))
            {
                scope.IsUnrestricted = true;
                return scope;
            }

            scope.CompanyIds = await db.UserCompanies.AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => x.CompanyId)
                .Distinct()
                .ToListAsync(cancellationToken);

            return scope;
        }

        public static async Task<bool> CanAccessEnsheabAsync(
            AfaEnergyDashboardPostgreDbContext db,
            CompanyAccessScope scope,
            long? ensheabId,
            CancellationToken cancellationToken)
        {
            if (scope.IsUnrestricted)
                return true;

            if (!ensheabId.HasValue || ensheabId.Value <= 0)
                return false;

            var companyId = await db.Ensheabs.AsNoTracking()
                .Where(x => x.Id == ensheabId.Value)
                .Select(x => x.CompanyId)
                .FirstOrDefaultAsync(cancellationToken);

            return scope.AllowsCompany(companyId);
        }

        public static async Task<bool> CanAccessItemAsync(
            AfaEnergyDashboardPostgreDbContext db,
            CompanyAccessScope scope,
            long itemId,
            CancellationToken cancellationToken)
        {
            if (scope.IsUnrestricted)
                return true;

            var companyId = await db.EnergyCarrierItems.AsNoTracking()
                .Where(x => x.Id == itemId)
                .Select(x => x.Ensheab.CompanyId)
                .FirstOrDefaultAsync(cancellationToken);

            return scope.AllowsCompany(companyId);
        }

        public static async Task<bool> CanAccessBillAsync(
            AfaEnergyDashboardPostgreDbContext db,
            CompanyAccessScope scope,
            long billId,
            CancellationToken cancellationToken)
        {
            if (scope.IsUnrestricted)
                return true;

            var companyId = await db.Bills.AsNoTracking()
                .Where(x => x.Id == billId)
                .Select(x => x.Ensheab.CompanyId)
                .FirstOrDefaultAsync(cancellationToken);

            return scope.AllowsCompany(companyId);
        }

        public static async Task<long[]> FilterEnsheabIdsAsync(
            AfaEnergyDashboardPostgreDbContext db,
            CompanyAccessScope scope,
            IEnumerable<long> ensheabIds,
            CancellationToken cancellationToken)
        {
            var ids = ensheabIds?.Distinct().ToArray() ?? Array.Empty<long>();
            if (scope.IsUnrestricted || ids.Length == 0)
                return ids;

            var allowed = await db.Ensheabs.AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .WhereAllowed(scope)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            return allowed.ToArray();
        }

        public static async Task<long[]> FilterItemIdsAsync(
            AfaEnergyDashboardPostgreDbContext db,
            CompanyAccessScope scope,
            IEnumerable<long> itemIds,
            CancellationToken cancellationToken)
        {
            var ids = itemIds?.Distinct().ToArray() ?? Array.Empty<long>();
            if (scope.IsUnrestricted || ids.Length == 0)
                return ids;

            var allowed = await db.EnergyCarrierItems.AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .WhereAllowed(scope)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            return allowed.ToArray();
        }

        private static async Task<bool> IsSystemAdminAsync(
            AfaEnergyDashboardPostgreDbContext db,
            string userId,
            CancellationToken cancellationToken)
        {
            var encryptedName = Security.Encrypt(AdminRoleName, AdminRoleKey);
            var roleNames = await db.UserRoles.AsNoTracking()
                .Where(x => x.UserId == userId && x.Role != null)
                .Select(x => x.Role.Name)
                .ToListAsync(cancellationToken);

            foreach (var roleName in roleNames)
            {
                if (string.IsNullOrEmpty(roleName))
                    continue;

                if (roleName == encryptedName || roleName == AdminRoleName)
                    return true;

                try
                {
                    if (Security.Decrypt(roleName, AdminRoleKey) == AdminRoleName)
                        return true;
                }
                catch
                {
                }
            }

            return false;
        }
    }

    public static class CompanyAccessFilters
    {
        public static IQueryable<Domain.Ensheab> WhereAllowed(this IQueryable<Domain.Ensheab> query, CompanyAccessScope scope)
        {
            if (scope != null && scope.IsUnrestricted)
                return query;

            var companyIds = scope?.CompanyIds ?? new List<long>();
            return query.Where(x => x.CompanyId != null && companyIds.Contains(x.CompanyId.Value));
        }

        public static IQueryable<Domain.EnergyCarrierItems> WhereAllowed(this IQueryable<Domain.EnergyCarrierItems> query, CompanyAccessScope scope)
        {
            if (scope != null && scope.IsUnrestricted)
                return query;

            var companyIds = scope?.CompanyIds ?? new List<long>();
            return query.Where(x => x.Ensheab != null && x.Ensheab.CompanyId != null && companyIds.Contains(x.Ensheab.CompanyId.Value));
        }

        public static IQueryable<Domain.Bill> WhereAllowed(this IQueryable<Domain.Bill> query, CompanyAccessScope scope)
        {
            if (scope != null && scope.IsUnrestricted)
                return query;

            var companyIds = scope?.CompanyIds ?? new List<long>();
            return query.Where(x => x.Ensheab != null && x.Ensheab.CompanyId != null && companyIds.Contains(x.Ensheab.CompanyId.Value));
        }

        public static IQueryable<Domain.Company> WhereAllowed(this IQueryable<Domain.Company> query, CompanyAccessScope scope)
        {
            if (scope != null && scope.IsUnrestricted)
                return query;

            var companyIds = scope?.CompanyIds ?? new List<long>();
            return query.Where(x => companyIds.Contains(x.Id));
        }
    }
}
