using System.Text.RegularExpressions;

namespace AfaEnergyDashboard.Application.Utilities
{
    public static class ExcelTitleMatcher
    {
        public static string NormalizeTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return string.Empty;

            var normalized = title.Trim();
            normalized = Regex.Replace(normalized, @"\([^)]*\)", string.Empty);
            normalized = Regex.Replace(normalized, @"\[[^\]]*\]", string.Empty);
            normalized = Regex.Replace(normalized, @"\s+", " ");
            return normalized.Trim();
        }

        public static bool TitlesMatch(string sourceTitle, string targetTitle)
        {
            var source = NormalizeTitle(sourceTitle);
            var target = NormalizeTitle(targetTitle);

            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(target))
                return false;

            if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
                return true;

            return source.Contains(target, StringComparison.OrdinalIgnoreCase)
                   || target.Contains(source, StringComparison.OrdinalIgnoreCase);
        }

        public static T FindBestMatch<T>(string excelTitle, IEnumerable<T> items, Func<T, string> titleSelector)
        {
            if (string.IsNullOrWhiteSpace(excelTitle))
                return default;

            var normalizedExcelTitle = NormalizeTitle(excelTitle);
            T exactMatch = default;
            T containsMatch = default;

            foreach (var item in items)
            {
                var itemTitle = titleSelector(item);
                if (string.IsNullOrWhiteSpace(itemTitle))
                    continue;

                if (string.Equals(NormalizeTitle(itemTitle), normalizedExcelTitle, StringComparison.OrdinalIgnoreCase))
                    return item;

                if (TitlesMatch(itemTitle, excelTitle))
                {
                    if (exactMatch == null || NormalizeTitle(itemTitle).Length > NormalizeTitle(titleSelector(exactMatch)).Length)
                        containsMatch = item;
                }
            }

            return containsMatch ?? exactMatch;
        }

        public static double GetSimilarityScore(string sourceTitle, string targetTitle)
        {
            var source = NormalizeTitle(sourceTitle);
            var target = NormalizeTitle(targetTitle);

            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(target))
                return 0;

            if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
                return 1;

            var distance = LevenshteinDistance(source, target);
            var maxLength = Math.Max(source.Length, target.Length);
            return maxLength == 0 ? 1 : 1.0 - (double)distance / maxLength;
        }

        public static T FindBestMatchWithThreshold<T>(
            string excelTitle,
            IEnumerable<T> items,
            Func<T, string> titleSelector,
            double minSimilarity = 0.8)
        {
            if (string.IsNullOrWhiteSpace(excelTitle))
                return default;

            var normalizedExcelTitle = NormalizeTitle(excelTitle);
            T bestMatch = default;
            var bestScore = -1.0;

            foreach (var item in items)
            {
                var itemTitle = titleSelector(item);
                if (string.IsNullOrWhiteSpace(itemTitle))
                    continue;

                var normalizedItemTitle = NormalizeTitle(itemTitle);
                if (string.Equals(normalizedItemTitle, normalizedExcelTitle, StringComparison.OrdinalIgnoreCase))
                    return item;

                var score = GetSimilarityScore(excelTitle, itemTitle);
                if (score < minSimilarity)
                    continue;

                if (bestMatch == null
                    || score > bestScore
                    || (Math.Abs(score - bestScore) < 0.0001 && normalizedItemTitle.Length > NormalizeTitle(titleSelector(bestMatch)).Length))
                {
                    bestScore = score;
                    bestMatch = item;
                }
            }

            return bestMatch;
        }

        private static int LevenshteinDistance(string source, string target)
        {
            var sourceLength = source.Length;
            var targetLength = target.Length;

            if (sourceLength == 0)
                return targetLength;

            if (targetLength == 0)
                return sourceLength;

            var distances = new int[sourceLength + 1, targetLength + 1];

            for (var i = 0; i <= sourceLength; i++)
                distances[i, 0] = i;

            for (var j = 0; j <= targetLength; j++)
                distances[0, j] = j;

            for (var i = 1; i <= sourceLength; i++)
            {
                for (var j = 1; j <= targetLength; j++)
                {
                    var cost = char.ToLowerInvariant(source[i - 1]) == char.ToLowerInvariant(target[j - 1]) ? 0 : 1;
                    distances[i, j] = Math.Min(
                        Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1),
                        distances[i - 1, j - 1] + cost);
                }
            }

            return distances[sourceLength, targetLength];
        }
    }
}
