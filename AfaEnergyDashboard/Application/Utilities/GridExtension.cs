using Kendo.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Utilities
{
    public static class GridExtension
    {
        public static List<T> GridSortingAsList<T>(this List<T> dbSet, SortDescriptor sortDescriptor)
        {
            if (sortDescriptor.SortDirection == ListSortDirection.Ascending)
                dbSet = dbSet.OrderBy(x => x.GetType().GetProperty(sortDescriptor.Member).GetValue(x)).ToList();
            else
                dbSet = dbSet.OrderByDescending(x => x.GetType().GetProperty(sortDescriptor.Member).GetValue(x)).ToList();

            return dbSet;
        }

        public static IQueryable<T> GridSortingAsQueryable<T>(this IQueryable<T> dbSet, SortDescriptor sortDescriptor)
        {
            if (sortDescriptor.SortDirection == ListSortDirection.Ascending)
                dbSet = dbSet.OrderBy(x => EF.Property<string>(x, sortDescriptor.Member)).AsQueryable();
            else
                dbSet = dbSet.OrderByDescending(x => EF.Property<string>(x, sortDescriptor.Member)).AsQueryable();

            return dbSet;
        }

        public static string GridSortingAsString(string tableName, SortDescriptor sortDescriptor)
        {
            string strSorting = tableName + (!tableName.ValueIsNullorEmpty() ? "." : "");
            if (sortDescriptor.SortDirection == ListSortDirection.Ascending)
                strSorting += sortDescriptor.Member + " ASC";
            else
                strSorting += sortDescriptor.Member + " DESC";

            return strSorting;
        }

        public static List<T> GridFilteringAsList<T>(this List<T> dbSet, FilterDescriptor filterDescriptor)
        {
            Int64 val = 0;
            switch (filterDescriptor.Operator)
            {
                case FilterOperator.IsContainedIn:
                case FilterOperator.Contains:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString().Contains(filterDescriptor.Value.ToString())).ToList();
                    break;
                case FilterOperator.DoesNotContain:
                    dbSet = dbSet.Where(x => !x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString().Contains(filterDescriptor.Value.ToString())).ToList();
                    break;
                case FilterOperator.StartsWith:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString().StartsWith(filterDescriptor.Value.ToString())).ToList();
                    break;
                case FilterOperator.EndsWith:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString().EndsWith(filterDescriptor.Value.ToString())).ToList();
                    break;
                case FilterOperator.IsEmpty:
                case FilterOperator.IsNull:
                case FilterOperator.IsNullOrEmpty:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString().Length == 0).ToList();
                    break;
                case FilterOperator.IsNotEmpty:
                case FilterOperator.IsNotNull:
                case FilterOperator.IsNotNullOrEmpty:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString().Length > 0).ToList();
                    break;
                case FilterOperator.IsEqualTo:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString() == filterDescriptor.Value.ToString()).ToList();
                    break;
                case FilterOperator.IsNotEqualTo:
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToString() != filterDescriptor.Value.ToString()).ToList();
                    break;
                case FilterOperator.IsGreaterThan:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToInt64() > val).ToList();
                    break;
                case FilterOperator.IsGreaterThanOrEqualTo:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToInt64() >= val).ToList();
                    break;
                case FilterOperator.IsLessThan:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToInt64() < val).ToList();
                    break;
                case FilterOperator.IsLessThanOrEqualTo:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => x.GetType().GetProperty(filterDescriptor.Member).GetValue(x).ToInt64() <= val).ToList();
                    break;
            }
            return dbSet;
        }

        public static IQueryable<T> GridFilteringAsQueryable<T>(this IQueryable<T> dbSet, FilterDescriptor filterDescriptor)
        {
            Int64 val = 0;
            switch (filterDescriptor.Operator)
            {
                case FilterOperator.IsContainedIn:
                case FilterOperator.Contains:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member).Contains(filterDescriptor.Value.ToString())).AsQueryable();
                    break;
                case FilterOperator.DoesNotContain:
                    dbSet = dbSet.Where(x => !EF.Property<string>(x, filterDescriptor.Member).Contains(filterDescriptor.Value.ToString())).AsQueryable();
                    break;
                case FilterOperator.StartsWith:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member).StartsWith(filterDescriptor.Value.ToString())).AsQueryable();
                    break;
                case FilterOperator.EndsWith:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member).EndsWith(filterDescriptor.Value.ToString())).AsQueryable();
                    break;
                case FilterOperator.IsEmpty:
                case FilterOperator.IsNull:
                case FilterOperator.IsNullOrEmpty:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member).Length == 0).AsQueryable();
                    break;
                case FilterOperator.IsNotEmpty:
                case FilterOperator.IsNotNull:
                case FilterOperator.IsNotNullOrEmpty:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member).Length > 0).AsQueryable();
                    break;
                case FilterOperator.IsEqualTo:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member) == filterDescriptor.Value.ToString()).AsQueryable();
                    break;
                case FilterOperator.IsNotEqualTo:
                    dbSet = dbSet.Where(x => EF.Property<string>(x, filterDescriptor.Member) != filterDescriptor.Value.ToString()).AsQueryable();
                    break;
                case FilterOperator.IsGreaterThan:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => EF.Property<Int64>(x, filterDescriptor.Member) > val).AsQueryable();
                    break;
                case FilterOperator.IsGreaterThanOrEqualTo:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => EF.Property<Int64>(x, filterDescriptor.Member) >= val).AsQueryable();
                    break;
                case FilterOperator.IsLessThan:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => EF.Property<Int64>(x, filterDescriptor.Member) < val).AsQueryable();
                    break;
                case FilterOperator.IsLessThanOrEqualTo:
                    val = filterDescriptor.Value.ToInt64();
                    dbSet = dbSet.Where(x => EF.Property<Int64>(x, filterDescriptor.Member) <= val).AsQueryable();
                    break;
            }
            return dbSet;
        }

        public static string GridFilteringAsString(string tableName, FilterDescriptor filterDescriptor)
        {
            string strFiltering = "", _tableName = (!tableName.ValueIsNullorEmpty(true) ? tableName + "." : "");

            switch (filterDescriptor.Operator)
            {
                case FilterOperator.IsContainedIn:
                case FilterOperator.Contains:
                    strFiltering = _tableName + filterDescriptor.Member + " LIKE N'%" + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" }) + "%'";
                    break;
                case FilterOperator.DoesNotContain:
                    strFiltering = _tableName + filterDescriptor.Member + " NOT LIKE N'%" + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" }) + "%'";
                    break;
                case FilterOperator.StartsWith:
                    strFiltering = _tableName + filterDescriptor.Member + " LIKE N'%" + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" }) + "'";
                    break;
                case FilterOperator.EndsWith:
                    strFiltering = _tableName + filterDescriptor.Member + " LIKE N'" + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" }) + "%'";
                    break;
                case FilterOperator.IsEmpty:
                case FilterOperator.IsNull:
                case FilterOperator.IsNullOrEmpty:
                    strFiltering = "(LEN(" + _tableName + filterDescriptor.Member + ") = 0 OR " + _tableName + filterDescriptor.Member + " IS NULL)";
                    break;
                case FilterOperator.IsNotEmpty:
                case FilterOperator.IsNotNull:
                case FilterOperator.IsNotNullOrEmpty:
                    strFiltering = "LEN(" + _tableName + filterDescriptor.Member + ") > 0";
                    break;
                case FilterOperator.IsEqualTo:
                    strFiltering = _tableName + filterDescriptor.Member + " = N'" + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" }) + "'";
                    break;
                case FilterOperator.IsNotEqualTo:
                    strFiltering = _tableName + filterDescriptor.Member + " <> N'" + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" }) + "'";
                    break;
                case FilterOperator.IsGreaterThan:
                    strFiltering = _tableName + filterDescriptor.Member + " > " + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" });
                    break;
                case FilterOperator.IsGreaterThanOrEqualTo:
                    strFiltering = _tableName + filterDescriptor.Member + " >= " + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" });
                    break;
                case FilterOperator.IsLessThan:
                    strFiltering = _tableName + filterDescriptor.Member + " < " + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" });
                    break;
                case FilterOperator.IsLessThanOrEqualTo:
                    strFiltering = _tableName + filterDescriptor.Member + " <= " + filterDescriptor.Value.ToString().RemoveSqlInjection(new string[] { "/" });
                    break;
            }
            return strFiltering;
        }

        public static Boolean ValueIsNullorEmpty(this string value, bool doTrim = false)
        {
            if (doTrim && value != null)
                return string.IsNullOrEmpty(value.Trim());
            return string.IsNullOrEmpty(value);
        }

        public static Int64 ToInt64(this object value)
        {
            return Int64.Parse(value.ToString().Split('.')[0]);
        }

        public static string RemoveSqlInjection(this string value, string[] exceptWords = null)
        {
            if (value.ValueIsNullorEmpty())
                return "";

            List<string> _sqlKeywords = @"select,insert,update,delete,exec,execute,create,table,function,master,proc,procedure,alter,drop,or,and,not,if,null,order by,convert,like,union,from,out,reconfigure,in,exist,declare".Split(',').ToList();
            List<string> _sqlOperands = @"(,),@,@@,#,##,*,/,+,^,\,--,/*,*/,{,},[,],;,!,&,%,~,<,<=,<>,>,>=,=,','',\""".Split(',').ToList();

            string safeValue = " " + value.Replace("\r\n", "").Replace("\n", "") + " ";

            List<string> sqlKeywords = _sqlKeywords.Select(x => x).ToList();
            List<string> sqlOperands = _sqlOperands.Select(x => x).ToList();

            if (exceptWords != null)
            {
                foreach (string _e in exceptWords)
                    foreach (string _o in _sqlOperands)
                        if (_o == _e.ToLower())
                            sqlOperands.Remove(_o);

                foreach (string _e in exceptWords)
                    foreach (string _s in _sqlKeywords)
                        if (_s == _e.ToLower())
                            sqlKeywords.Remove(_s);
            }

            foreach (string o in sqlOperands)
                safeValue = safeValue.Replace(o, "", StringComparison.OrdinalIgnoreCase);

            foreach (string s in sqlKeywords)
                safeValue = safeValue.Replace(" " + s + " ", "", StringComparison.OrdinalIgnoreCase);

            return safeValue.Trim();
        }
    }
}
