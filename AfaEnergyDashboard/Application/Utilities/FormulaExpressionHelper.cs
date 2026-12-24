using System.Globalization;
using System.Text.RegularExpressions;

namespace AfaEnergyDashboard.Application.Utilities
{
    public static class FormulaExpressionHelper
    {
        public const string InvalidFormulaMessage = "فرمول محاسبه معتبر نیست. از کد آیتم‌ها و عملگرهای مجاز استفاده کنید.";

        /// <summary>Functions documented for energy-carrier item formulas (mXparser).</summary>
        public static IReadOnlyList<string> DocumentedFunctions { get; } = new[]
        {
            "if", "max", "sqrt", "power", "cos"
        };

        public static string Normalize(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula))
                return string.Empty;

            var normalized = formula.Trim()
                .Replace("×", "*")
                .Replace("÷", "/")
                .Replace("٪", "%");

            normalized = Regex.Replace(normalized, @"\s+", string.Empty);
            normalized = Regex.Replace(normalized, @"(\d+(?:\.\d+)?)%", "$1/100");

            return normalized;
        }

        public static string SubstituteItemCodes(string formula, IEnumerable<string> itemCodes, string replacement)
        {
            if (string.IsNullOrEmpty(formula))
                return formula;

            var result = formula;
            foreach (var code in OrderCodesByLength(itemCodes))
                result = ReplaceWholeToken(result, code, replacement);

            return result;
        }

        public static string SubstituteItemValues(string formula, IEnumerable<KeyValuePair<string, decimal>> values)
        {
            if (string.IsNullOrEmpty(formula))
                return formula;

            var result = formula;
            foreach (var pair in OrderByCodeLength(values))
            {
                result = ReplaceWholeToken(
                    result,
                    pair.Key,
                    pair.Value.ToString(CultureInfo.InvariantCulture));
            }

            return result;
        }

        /// <summary>
        /// Replaces an item code only when it is a whole token.
        /// A short code such as "x" must not match the letter inside "max".
        /// </summary>
        private static string ReplaceWholeToken(string formula, string token, string replacement)
        {
            if (string.IsNullOrEmpty(formula) || string.IsNullOrEmpty(token))
                return formula;

            return Regex.Replace(
                formula,
                $@"(?<![\p{{L}}\p{{N}}_]){Regex.Escape(token)}(?![\p{{L}}\p{{N}}_])",
                _ => replacement);
        }

        public static bool TryValidate(string formula, IEnumerable<string> itemCodes, out string errorMessage)
        {
            errorMessage = null;
            var normalized = Normalize(formula);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                errorMessage = "فرمول محاسبه را وارد کنید";
                return false;
            }

            if (!HasBalancedParentheses(normalized))
            {
                errorMessage = "تعداد پرانتزهای باز و بسته در فرمول برابر نیست";
                return false;
            }

            var probe = SubstituteItemCodes(normalized, itemCodes, "1");
            var expression = new org.mariuszgromada.math.mxparser.Expression(probe);
            if (!expression.checkSyntax())
            {
                errorMessage = InvalidFormulaMessage;
                return false;
            }

            return true;
        }

        public static IEnumerable<string> OrderCodesByLength(IEnumerable<string> itemCodes)
        {
            return itemCodes
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .OrderByDescending(c => c.Length);
        }

        private static IEnumerable<KeyValuePair<string, decimal>> OrderByCodeLength(
            IEnumerable<KeyValuePair<string, decimal>> values)
        {
            return values
                .Where(v => !string.IsNullOrEmpty(v.Key))
                .OrderByDescending(v => v.Key.Length);
        }

        private static bool HasBalancedParentheses(string formula)
        {
            var openCount = formula.Count(ch => ch == '(');
            var closeCount = formula.Count(ch => ch == ')');
            return openCount == closeCount;
        }
    }
}
