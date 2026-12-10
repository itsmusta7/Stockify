using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class DailyClosingRepository
    {
        private const string SqlDateFormat = "yyyy-MM-dd HH:mm:ss";

        private static DateTime ParseDbDate(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DateTime.MinValue;

            string[] formats =
            {
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd HH:mm:ss.fff",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss.fff",
                "yyyy-MM-dd"
            };

            if (DateTime.TryParseExact(raw.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact))
                return exact;
            if (DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var iso))
                return iso.ToLocalTime();
            if (DateTime.TryParse(raw.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.None, out var local))
                return local;

            return DateTime.MinValue;
        }

        private static bool IsTimestampCoveredByClosings(DateTime timestamp, List<(DateTime Start, DateTime End)> ranges)
        {
            if (timestamp == DateTime.MinValue) return false;
            return ranges.Any(r => timestamp >= r.Start.AddSeconds(-1) && timestamp <= r.End.AddSeconds(1));
        }

        public DateTime GetLastClosingTime()
        {
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            using var cmd = new SqliteCommand(
                "SELECT EndTime FROM DailyClosings ORDER BY Id DESC LIMIT 1;",
                connection);

            var result = cmd.ExecuteScalar()?.ToString();
            return ParseDbDate(result);
        }

        public DailyClosing GetCurrentDaySummary()
        {
            var closings = GetAllClosings();
            var ranges = closings
                .Where(c => c.StartTime != DateTime.MinValue && c.EndTime != DateTime.MinValue)
                .Select(c => (c.StartTime, c.EndTime))
                .ToList();

            DateTime now = DateTime.Now;
            DateTime lastClose = closings.FirstOrDefault()?.EndTime ?? DateTime.MinValue;
            DateTime startTime = lastClose != DateTime.MinValue ? lastClose : now.Date;

            int salesCount = 0;
            decimal totalSales = 0m;
            decimal totalPurchases = 0m;

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            using (var salesCmd = new SqliteCommand("SELECT TotalPrice, SaleDate FROM Sales;", connection))
            using (var reader = salesCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    decimal amount = reader.IsDBNull(0) ? 0m : Convert.ToDecimal(reader.GetValue(0), CultureInfo.InvariantCulture);
                    string rawDate = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    DateTime saleDate = ParseDbDate(rawDate);

                    if (!IsTimestampCoveredByClosings(saleDate, ranges))
                    {
                        salesCount++;
                        totalSales += amount;
                    }
                }
            }

            using (var purchasesCmd = new SqliteCommand("SELECT TotalCost, PurchaseDate FROM Purchases;", connection))
            using (var reader = purchasesCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    decimal cost = reader.IsDBNull(0) ? 0m : Convert.ToDecimal(reader.GetValue(0), CultureInfo.InvariantCulture);
                    string rawDate = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    DateTime pDate = ParseDbDate(rawDate);

                    if (!IsTimestampCoveredByClosings(pDate, ranges))
                    {
                        totalPurchases += cost;
                    }
                }
            }

            return new DailyClosing
            {
                StartTime = startTime,
                EndTime = now,
                SalesCount = salesCount,
                TotalSales = totalSales,
                TotalPurchases = totalPurchases,
                NetProfit = totalSales - totalPurchases
            };
        }

        public void CloseCurrentDay()
        {
            var summary = GetCurrentDaySummary();

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            using var cmd = new SqliteCommand(@"
                INSERT INTO DailyClosings (StartTime, EndTime, SalesCount, TotalSales, TotalPurchases, NetProfit)
                VALUES (@start, @end, @count, @sales, @purchases, @net);",
                connection);

            cmd.Parameters.AddWithValue("@start", summary.StartTime.ToString(SqlDateFormat, CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@end", summary.EndTime.ToString(SqlDateFormat, CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@count", summary.SalesCount);
            cmd.Parameters.AddWithValue("@sales", Convert.ToDouble(summary.TotalSales, CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@purchases", Convert.ToDouble(summary.TotalPurchases, CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@net", Convert.ToDouble(summary.NetProfit, CultureInfo.InvariantCulture));

            cmd.ExecuteNonQuery();
        }

        public void DeleteClosing(int id)
        {
            var closing = GetAllClosings().FirstOrDefault(c => c.Id == id);

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            if (closing != null && closing.StartTime != DateTime.MinValue && closing.EndTime != DateTime.MinValue)
            {
                DateTime startBound = closing.StartTime.AddSeconds(-1);
                DateTime endBound = closing.EndTime.AddSeconds(1);

                var saleIdsToDelete = new List<int>();
                using (var selectSales = new SqliteCommand("SELECT Id, SaleDate FROM Sales;", connection, transaction))
                using (var reader = selectSales.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int saleId = reader.GetInt32(0);
                        DateTime sDate = ParseDbDate(reader.IsDBNull(1) ? "" : reader.GetString(1));
                        if (sDate != DateTime.MinValue && sDate >= startBound && sDate <= endBound)
                        {
                            saleIdsToDelete.Add(saleId);
                        }
                    }
                }

                foreach (int saleId in saleIdsToDelete)
                {
                    using var delSale = new SqliteCommand("DELETE FROM Sales WHERE Id = @id;", connection, transaction);
                    delSale.Parameters.AddWithValue("@id", saleId);
                    delSale.ExecuteNonQuery();
                }

                var purchaseIdsToDelete = new List<int>();
                using (var selectPurchases = new SqliteCommand("SELECT Id, PurchaseDate FROM Purchases;", connection, transaction))
                using (var reader = selectPurchases.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int pId = reader.GetInt32(0);
                        DateTime pDate = ParseDbDate(reader.IsDBNull(1) ? "" : reader.GetString(1));
                        if (pDate != DateTime.MinValue && pDate >= startBound && pDate <= endBound)
                        {
                            purchaseIdsToDelete.Add(pId);
                        }
                    }
                }

                foreach (int pId in purchaseIdsToDelete)
                {
                    using var delPurchase = new SqliteCommand("DELETE FROM Purchases WHERE Id = @id;", connection, transaction);
                    delPurchase.Parameters.AddWithValue("@id", pId);
                    delPurchase.ExecuteNonQuery();
                }
            }

            using var delClosing = new SqliteCommand("DELETE FROM DailyClosings WHERE Id = @id;", connection, transaction);
            delClosing.Parameters.AddWithValue("@id", id);
            delClosing.ExecuteNonQuery();

            transaction.Commit();
        }

        public List<DailyClosing> GetAllClosings()
        {
            var list = new List<DailyClosing>();
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            using var cmd = new SqliteCommand(
                "SELECT Id, StartTime, EndTime, SalesCount, TotalSales, TotalPurchases, NetProfit FROM DailyClosings ORDER BY Id DESC;",
                connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DailyClosing
                {
                    Id = reader.GetInt32(0),
                    StartTime = ParseDbDate(reader.IsDBNull(1) ? null : reader.GetString(1)),
                    EndTime = ParseDbDate(reader.IsDBNull(2) ? null : reader.GetString(2)),
                    SalesCount = reader.GetInt32(3),
                    TotalSales = Convert.ToDecimal(reader.GetValue(4), CultureInfo.InvariantCulture),
                    TotalPurchases = Convert.ToDecimal(reader.GetValue(5), CultureInfo.InvariantCulture),
                    NetProfit = Convert.ToDecimal(reader.GetValue(6), CultureInfo.InvariantCulture)
                });
            }

            return list;
        }

        public List<Sale> GetSalesForClosing(DateTime start, DateTime end)
        {
            var list = new List<Sale>();
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            using var cmd = new SqliteCommand(
                "SELECT Id, ProductId, ProductName, Sku, Quantity, UnitPrice, TotalPrice, SaleDate FROM Sales ORDER BY Id DESC;",
                connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DateTime saleDate = ParseDbDate(reader.IsDBNull(7) ? null : reader.GetString(7));
                if (saleDate != DateTime.MinValue && saleDate >= start.AddSeconds(-1) && saleDate <= end.AddSeconds(1))
                {
                    list.Add(new Sale
                    {
                        Id = reader.GetInt32(0),
                        ProductId = reader.GetInt32(1),
                        ProductName = reader.GetString(2),
                        Sku = reader.GetString(3),
                        Quantity = reader.GetInt32(4),
                        UnitPrice = Convert.ToDecimal(reader.GetValue(5), CultureInfo.InvariantCulture),
                        TotalPrice = Convert.ToDecimal(reader.GetValue(6), CultureInfo.InvariantCulture),
                        SaleDate = saleDate
                    });
                }
            }

            return list;
        }
    }
}