using AfaEnergyDashboard.Domain;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Utilities
{
    public static class FormulaCalculator
    {
        public static string ResolveFormula(
            Domain.EnergyCarrierItems item,
            IReadOnlyList<EnergyCarrierItemFormula> history,
            DateTime referenceDate)
        {
            if (item.Type != "فرمول")
                return null;

            var date = referenceDate.Date;
            var matched = history
                .Where(f => f.EnergyCarrierItemId == item.Id
                            && f.EffectiveFromDate.Date <= date
                            && (f.EffectiveToDate == null || f.EffectiveToDate.Value.Date >= date))
                .OrderByDescending(f => f.EffectiveFromDate)
                .FirstOrDefault();

            return matched?.Formula ?? item.Formula;
        }

        public static Dictionary<string, decimal> Calculate(
            IEnumerable<(string Code, string Formula)> formulas,
            Dictionary<string, decimal> values)
        {
            var result = new Dictionary<string, decimal>();

            foreach (var (code, formula) in formulas)
            {
                if (string.IsNullOrWhiteSpace(formula))
                    continue;

                var formulaStr = FormulaExpressionHelper.Normalize(formula);
                formulaStr = FormulaExpressionHelper.SubstituteItemValues(formulaStr, values);
                formulaStr = FormulaExpressionHelper.SubstituteItemValues(formulaStr, result);

                var expression = new org.mariuszgromada.math.mxparser.Expression(formulaStr);
                var evaluation = expression.calculate();

                if (!double.IsNaN(evaluation))
                    result[code] = Convert.ToDecimal(evaluation);
            }

            return result;
        }

        public static async Task RecalculateBillsForEnsheabAsync(
            Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db,
            long? ensheabId,
            CancellationToken cancellationToken = default)
        {
            if (!ensheabId.HasValue)
                return;

            var items = await db.EnergyCarrierItems
                .AsNoTracking()
                .Where(x => x.EnsheabId == ensheabId)
                .ToListAsync(cancellationToken);

            if (!items.Any())
                return;

            var itemIds = items.Select(x => x.Id).ToList();
            var formulaHistory = await db.EnergyCarrierItemFormulas
                .AsNoTracking()
                .Where(x => itemIds.Contains(x.EnergyCarrierItemId))
                .ToListAsync(cancellationToken);

            var bills = await db.Bills
                .AsNoTracking()
                .Where(x => x.EnsheabId == ensheabId)
                .Select(x => new { x.Id, x.CurrentReadingDate })
                .ToListAsync(cancellationToken);

            if (!bills.Any())
                return;

            var billIds = bills.Select(x => x.Id).ToList();
            var savedValues = await db.BillEnergyCarrierItems
                .Where(x => billIds.Contains(x.BillId.Value))
                .ToListAsync(cancellationToken);

            var fixedItems = items.Where(x => x.Type == "ثابت").ToList();
            var formulaItems = items.Where(x => x.Type == "فرمول").ToList();

            foreach (var bill in bills)
            {
                var values = new Dictionary<string, decimal>();

                foreach (var fixedItem in fixedItems)
                {
                    var saved = savedValues.FirstOrDefault(x =>
                        x.BillId == bill.Id && x.EnergyCarrierItemId == fixedItem.Id);
                    if (saved != null)
                        values[fixedItem.Code] = saved.Value;
                }

                var formulasForBill = formulaItems
                    .Select(x => (x.Code, Formula: ResolveFormula(x, formulaHistory, bill.CurrentReadingDate)))
                    .Where(x => !string.IsNullOrWhiteSpace(x.Formula))
                    .ToList();

                var calculated = Calculate(formulasForBill, values);

                foreach (var formulaItem in formulaItems)
                {
                    if (!calculated.TryGetValue(formulaItem.Code, out var calculatedValue))
                        continue;

                    var existing = savedValues.FirstOrDefault(x =>
                        x.BillId == bill.Id && x.EnergyCarrierItemId == formulaItem.Id);

                    if (existing != null)
                    {
                        existing.Value = Math.Round(calculatedValue, 3, MidpointRounding.AwayFromZero);
                        existing.RegisterDateTime = DateTime.Now;
                    }
                    else
                    {
                        var entity = new Domain.BillEnergyCarrierItem
                        {
                            BillId = bill.Id,
                            EnergyCarrierItemId = formulaItem.Id,
                            Value = Math.Round(calculatedValue, 3, MidpointRounding.AwayFromZero),
                            RegisterDateTime = DateTime.Now
                        };
                        await db.BillEnergyCarrierItems.AddAsync(entity, cancellationToken);
                        savedValues.Add(entity);
                    }
                }
            }

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
