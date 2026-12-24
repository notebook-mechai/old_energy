using AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.EnergyCarrierItems
{
    internal sealed class EnergyCarrierItemsCopyScope
    {
        public string Error { get; init; }
        public List<Domain.EnergyCarrierItems> SourceItems { get; init; } = new();
        public List<Domain.EnergyCarrierItems> TargetItems { get; init; } = new();
        public Dictionary<string, Domain.EnergyCarrierItems> SourceByCode { get; init; }
        public HashSet<long> TargetItemIdsWithValues { get; init; } = new();
    }

    internal sealed class EnergyCarrierItemsCopyPlan
    {
        public List<(Domain.EnergyCarrierItems Source, Domain.EnergyCarrierItems Target)> Updates { get; } = new();
        public List<Domain.EnergyCarrierItems> Creates { get; } = new();
        public List<Domain.EnergyCarrierItems> Deletes { get; } = new();
        public List<Domain.EnergyCarrierItems> Kept { get; } = new();
        public List<EnergyCarrierItemsCopyItemViewModel> FixedToFormula { get; } = new();
    }

    internal static class EnergyCarrierItemsCopyPlanner
    {
        public static async Task<EnergyCarrierItemsCopyScope> LoadAsync(
            Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db,
            long sourceEnsheabId,
            long targetEnsheabId,
            long energyCarrierId,
            CancellationToken cancellationToken)
        {
            if (sourceEnsheabId <= 0 || targetEnsheabId <= 0)
            {
                return Error("انشعاب مبدأ و مقصد را انتخاب کنید");
            }

            if (sourceEnsheabId == targetEnsheabId)
            {
                return Error("انشعاب مبدأ و مقصد نمی‌تواند یکسان باشد");
            }

            var ensheabs = await db.Ensheabs.AsNoTracking()
                .Where(x => x.Id == sourceEnsheabId || x.Id == targetEnsheabId)
                .Select(x => new { x.Id, x.EnergyCarrierId })
                .ToListAsync(cancellationToken);

            if (ensheabs.Count != 2 || ensheabs.Any(x => x.EnergyCarrierId != energyCarrierId))
            {
                return Error("انشعاب انتخاب‌شده برای این حامل انرژی معتبر نیست");
            }

            var sourceItems = await db.EnergyCarrierItems.AsNoTracking()
                .Where(x => x.EnsheabId == sourceEnsheabId)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            if (sourceItems.Count == 0)
            {
                return Error("انشعاب مبدأ آیتمی برای کپی ندارد");
            }

            var sourceByCode = new Dictionary<string, Domain.EnergyCarrierItems>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in sourceItems)
            {
                var code = NormalizeCode(item.Code);
                if (string.IsNullOrEmpty(code))
                {
                    return Error("یکی از آیتم‌های انشعاب مبدأ کد ندارد و قابل کپی نیست");
                }

                if (!sourceByCode.TryAdd(code, item))
                {
                    return Error($"کد {item.Code} در انشعاب مبدأ تکراری است");
                }
            }

            var targetItems = await db.EnergyCarrierItems.AsNoTracking()
                .Where(x => x.EnsheabId == targetEnsheabId)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            var targetIds = targetItems.Select(x => x.Id).ToList();
            var targetItemIdsWithValues = targetIds.Count == 0
                ? new HashSet<long>()
                : (await db.BillEnergyCarrierItems.AsNoTracking()
                    .Where(x => x.EnergyCarrierItemId != null && targetIds.Contains(x.EnergyCarrierItemId.Value))
                    .Select(x => x.EnergyCarrierItemId.Value)
                    .Distinct()
                    .ToListAsync(cancellationToken))
                .ToHashSet();

            return new EnergyCarrierItemsCopyScope
            {
                SourceItems = sourceItems,
                TargetItems = targetItems,
                SourceByCode = sourceByCode,
                TargetItemIdsWithValues = targetItemIdsWithValues
            };
        }

        public static EnergyCarrierItemsCopyPlan Build(EnergyCarrierItemsCopyScope scope)
        {
            var plan = new EnergyCarrierItemsCopyPlan();
            var targetGroups = scope.TargetItems
                .GroupBy(x => NormalizeCode(x.Code), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.OrderBy(i => i.Id).ToList(), StringComparer.OrdinalIgnoreCase);

            var matchedIds = new HashSet<long>();
            foreach (var source in scope.SourceByCode.Values.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id))
            {
                var code = NormalizeCode(source.Code);
                if (!targetGroups.TryGetValue(code, out var group))
                {
                    plan.Creates.Add(source);
                    continue;
                }

                var canonical = group[0];
                matchedIds.Add(canonical.Id);
                plan.Updates.Add((source, canonical));
                if (!IsFormula(canonical.Type) && IsFormula(source.Type))
                {
                    plan.FixedToFormula.Add(ToViewModel(source));
                }

                foreach (var extra in group.Skip(1))
                {
                    if (scope.TargetItemIdsWithValues.Contains(extra.Id))
                        plan.Kept.Add(extra);
                    else
                        plan.Deletes.Add(extra);
                }
            }

            foreach (var target in scope.TargetItems)
            {
                if (matchedIds.Contains(target.Id))
                    continue;

                if (scope.SourceByCode.ContainsKey(NormalizeCode(target.Code)))
                    continue;

                if (scope.TargetItemIdsWithValues.Contains(target.Id))
                    plan.Kept.Add(target);
                else
                    plan.Deletes.Add(target);
            }

            return plan;
        }

        public static EnergyCarrierItemsCopyItemViewModel ToViewModel(Domain.EnergyCarrierItems item)
        {
            return new EnergyCarrierItemsCopyItemViewModel
            {
                Code = item.Code,
                Title = item.Title
            };
        }

        public static string NormalizeCode(string code)
        {
            return (code ?? string.Empty).Trim();
        }

        public static bool IsFormula(string type)
        {
            return string.Equals(type, "فرمول", StringComparison.Ordinal);
        }

        private static EnergyCarrierItemsCopyScope Error(string message)
        {
            return new EnergyCarrierItemsCopyScope { Error = message };
        }
    }
}
