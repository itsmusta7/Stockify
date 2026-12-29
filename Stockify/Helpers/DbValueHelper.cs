using System;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Stockify.Helpers
{
    internal static class DbValueHelper
    {
        public const string SqlDateFormat = "yyyy-MM-dd HH:mm:ss";

        private static readonly string[] DateFormats =
        {
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd HH:mm:ss.fff",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss.fff",
            "yyyy-MM-dd"
        };

        public static DateTime ParseDate(string? raw, DateTime fallback)
        {
            if (string.IsNullOrWhiteSpace(raw)) return fallback;

            string trimmed = raw.Trim();
            if (DateTime.TryParseExact(trimmed, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
                return exact;
            if (DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var iso))
                return iso.Kind == DateTimeKind.Utc ? iso.ToLocalTime() : iso;
            if (DateTime.TryParse(trimmed, CultureInfo.CurrentCulture, DateTimeStyles.None, out var local))
                return local;

            return fallback;
        }

        public static string FormatDate(DateTime value)
        {
            return value.ToString(SqlDateFormat, CultureInfo.InvariantCulture);
        }

        public static double ToSqlMoney(decimal value)
        {
            return Convert.ToDouble(Math.Round(value, 2, MidpointRounding.AwayFromZero), CultureInfo.InvariantCulture);
        }

        public static decimal ReadDecimal(SqliteDataReader reader, int ordinal)
        {
            if (reader.IsDBNull(ordinal)) return 0m;
            return Math.Round(Convert.ToDecimal(reader.GetValue(ordinal), CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);
        }
    }
}
