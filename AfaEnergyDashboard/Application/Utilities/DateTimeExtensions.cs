using System.Text.RegularExpressions;
using MD.PersianDateTime.Standard;

namespace AfaEnergyDashboard.Application.Utilities
{
    public static class DateTimeExtensions
    {
        public static string GetPersianDay(string enDay)
        {
            string day = "";
            switch (enDay)
            {
                case "Saturday":
                    day = "شنبه";
                    break;
                case "Sunday":
                    day = "یک شنبه";
                    break;
                case "Monday":
                    day = "دو شنبه";
                    break;
                case "Tuesday":
                    day = "سه شنبه";
                    break;
                case "Wednesday":
                    day = "چهار شنبه";
                    break;
                case "Thursday":
                    day = "پنج شنبه";
                    break;
                case "Friday":
                    day = "جمعه";
                    break;
            }

            return day;
        }

        public static string GetPersianMonth(string pmotn)
        {
            string month = "";
            switch (pmotn)
            {
                case "01":
                    month = "فروردین";
                    break;
                case "02":
                    month = "اردیبهشت";
                    break;
                case "03":
                    month = "خرداد";
                    break;
                case "04":
                    month = "تیر";
                    break;
                case "05":
                    month = "مرداد";
                    break;
                case "06":
                    month = "شهریور";
                    break;
                case "07":
                    month = "مهر";
                    break;
                case "08":
                    month = "آبان";
                    break;
                case "09":
                    month = "آذر";
                    break;
                case "10":
                    month = "دی";
                    break;
                case "11":
                    month = "بهمن";
                    break;
                case "12":
                    month = "اسفند";
                    break;
            }

            return month;
        }

        public static int GetMonthNumber(string month)
        {
            return month switch
            {
                "فروردین" => 1,
                "اردیبهشت" => 2,
                "خرداد" => 3,
                "تیر" => 4,
                "مرداد" => 5,
                "شهریور" => 6,
                "مهر" => 7,
                "آبان" => 8,
                "آذر" => 9,
                "دی" => 10,
                "بهمن" => 11,
                "اسفند" => 12,
                _ => 1
            };
        }

        public static string NormalizePersianDateInput(string date)
        {
            if (string.IsNullOrWhiteSpace(date))
                return string.Empty;

            var normalized = PersianToEnglish(date.Trim());
            normalized = Regex.Replace(normalized, @"\s+", " ");

            var yearFirstMatch = Regex.Match(normalized, @"^(\d{4})[./-](\d{1,2})[./-](\d{1,2})(?:\s+(\d{1,2}:\d{2}(?::\d{2})?))?$");
            if (yearFirstMatch.Success)
            {
                var year = yearFirstMatch.Groups[1].Value;
                var month = yearFirstMatch.Groups[2].Value.PadLeft(2, '0');
                var day = yearFirstMatch.Groups[3].Value.PadLeft(2, '0');
                var time = yearFirstMatch.Groups[4].Success ? $" {yearFirstMatch.Groups[4].Value}" : string.Empty;
                return $"{year}/{month}/{day}{time}";
            }

            var dayFirstMatch = Regex.Match(normalized, @"^(\d{1,2})[./-](\d{1,2})[./-](\d{4})(?:\s+(\d{1,2}:\d{2}(?::\d{2})?))?$");
            if (dayFirstMatch.Success)
            {
                var year = dayFirstMatch.Groups[3].Value;
                var month = dayFirstMatch.Groups[2].Value.PadLeft(2, '0');
                var day = dayFirstMatch.Groups[1].Value.PadLeft(2, '0');
                var time = dayFirstMatch.Groups[4].Success ? $" {dayFirstMatch.Groups[4].Value}" : string.Empty;
                return $"{year}/{month}/{day}{time}";
            }

            return normalized;
        }

        public static DateTime ConvertShamsiToMiladi(this string date)
        {
            var normalizedDate = NormalizePersianDateInput(date);
            PersianDateTime persianDateTime = PersianDateTime.Parse(normalizedDate);
            return persianDateTime.ToDateTime();
        }

        public static string ConvertMiladiToShamsi(this DateTime? date, string format)
        {
            PersianDateTime persianDateTime = new PersianDateTime(date);
            return persianDateTime.ToString(format);
        }

        public static DateTimeResult CheckShamsiDateTime(this string date)
        {
            try
            {
                var normalizedDate = NormalizePersianDateInput(date);
                DateTime miladiDate = PersianDateTime.Parse(normalizedDate).ToDateTime();
                return new DateTimeResult { MiladiDate = miladiDate, IsShamsi = true };
            }

            catch
            {
                return new DateTimeResult { IsShamsi = false };
            }
        }

        public static DateTime DateTimeWithOutMilliSecends(DateTime dateTime) => dateTime.AddTicks(-(dateTime.Ticks % TimeSpan.TicksPerSecond));

        public static List<DateTime?> GetDateTimeForSearch(this string searchText)
        {
            DateTime? startDateTime = Convert.ToDateTime("01/01/01");
            DateTime? endDateTime = Convert.ToDateTime("01/01/01");
            var dateTimeResult = searchText.CheckShamsiDateTime();

            if (dateTimeResult.IsShamsi)
            {
                startDateTime = dateTimeResult.MiladiDate;
                if (searchText.Contains(":"))
                    endDateTime = startDateTime;
                else
                    endDateTime = startDateTime.Value.Date + new TimeSpan(23, 59, 59);
            }

            return new List<DateTime?>() { startDateTime, endDateTime };
        }

        public static bool IsInTimeRange(this DateTime obj, DateTime timeRangeFrom, DateTime timeRangeTo)
        {
            TimeSpan time = obj.TimeOfDay, t1From = timeRangeFrom.TimeOfDay, t1To = timeRangeTo.TimeOfDay;

            // if the time from is smaller than the time to, just filter by range
            if (t1From <= t1To)
            {
                return time >= t1From && time <= t1To;
            }

            // time from is greater than time to so two time intervals have to be created: one {timeFrom-12AM) and another one {12AM to timeTo}
            TimeSpan t2From = TimeSpan.MinValue, t2To = t1To;
            t1To = TimeSpan.MaxValue;

            return (time >= t1From && time <= t1To) || (time >= t2From && time <= t2To);
        }

        public static string GetDayOddorEven(string enDay)
        {
            string day = "";
            switch (enDay)
            {
                case "Saturday":
                    day = "زوج";
                    break;
                case "Sunday":
                    day = "فرد";
                    break;
                case "Monday":
                    day = "زوج";
                    break;
                case "Tuesday":
                    day = "فرد";
                    break;
                case "Wednesday":
                    day = "زوج";
                    break;
                case "Thursday":
                    day = "فرد";
                    break;
                case "Friday":
                    day = "زوج";
                    break;
            }

            return day;
        }

        public static string PersianToEnglish(string strNum)
        {
            string[] persion = { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };
            string[] english = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

            string chash = strNum;
            for (int i = 0; i < 10; i++)
                chash = chash.Replace(persion[i], english[i]);
            return chash;
        }

        public static string EnglishToPersian(string strNum)
        {
            string[] persion = { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };
            string[] english = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

            string chash = strNum;
            for (int i = 0; i < 10; i++)
                chash = chash.Replace(english[i], persion[i]);
            return chash;
        }
    }

    public class DateTimeResult
    {
        public bool IsShamsi { get; set; }
        public DateTime? MiladiDate { get; set; }
    }
}
