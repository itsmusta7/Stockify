using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Helpers;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class DailyClosingRepository
    {
        private static bool IsCoveredByLegacyRanges(DateTime timestamp, List<(DateTime Start, DateTime End)> ranges)
        {
            if (timestamp == DateTime.MinValue || ranges.Count == 0) return false;
            return ranges.Any(r => timestamp >= r.Start && timestamp <= r.End);
        }

        private static List<DailyClosing> ReadAllClosings(SqliteConnection connection, SqliteTransaction? transaction = null)
        {
            var list = new List<DailyClosing>();
            using var cmd = new SqliteCommand(
                "SELECT Id, StartTime, EndTime, SalesCount, TotalSales, TotalPurchases, NetProfit FROM DailyClosings ORDER BY Id DESC;",
                connection,
                transaction);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DailyClosing
                {
                    Id = reader.GetInt32(0),
                    StartTime = DbValueHelper.ParseDate(reader.IsDBNull(1) ? null : reader.GetString(1), DateTime.MinValue),
                    EndTime = DbValueHelper.ParseDate(reader.IsDBNull(2) ? null : reader.GetString(2), DateTime.MinValue),
                    SalesCount = reader.GetInt32(3),
                    TotalSales = DbValueHelper.ReadDecimal(reader, 4),
                    TotalPurchases = DbValueHelper.ReadDecimal(reader, 5),
                    NetProfit = DbValueHelper.ReadDecimal(reader, 6)
                });
            }

            return list;
        }

        private static HashSet<int> GetClosingIdsWithLinkedTransactions(SqliteConnection connection, SqliteTransaction? transaction = null)
        {
            var ids = new HashSet<int>();
            const string sql = @"
                SELECT DISTINCT ClosingId FROM Sales WHERE ClosingId IS NOT NULL
                UNION
                SELECT DISTINCT ClosingId FROM Purchases WHERE ClosingId IS NOT NULL;";

            using var cmd = new SqliteCommand(sql, connection, transaction);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (!reader.IsDBNull(0)) ids.Add(reader.GetInt32(0));
            }
            return ids;
        }

        private static (DailyClosing Summary, List<int> SaleIds, List<int> PurchaseIds) ComputeCurrentDay(
            SqliteConnection connection,
            SqliteTransaction? transaction = null)
        {
            var closings = ReadAllClosings(connection, transaction);
            var linkedIds = GetClosingIdsWithLinkedTransactions(connection, transaction);

            // Only treat closings created before the ClosingId migration as timestamp ranges
            var legacyRanges = closings
                .Where(c => !linkedIds.Contains(c.Id) && c.StartTime != DateTime.MinValue && c.EndTime != DateTime.MinValue)
                .Select(c => (c.StartTime, c.EndTime))
                .ToList();

            DateTime now = DateTime.Now;
            DateTime lastClose = closings.FirstOrDefault()?.EndTime ?? DateTime.MinValue;
            DateTime startTime = lastClose != DateTime.MinValue ? lastClose : now.Date;

            int salesCount = 0;
            decimal totalSales = 0m;
            decimal totalPurchases = 0m;
            var saleIds = new List<int>();
            var purchaseIds = new List<int>();

            using (var salesCmd = new SqliteCommand("SELECT Id, TotalPrice, SaleDate FROM Sales WHERE ClosingId IS NULL;", connection, transaction))
            using (var reader = salesCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    decimal amount = DbValueHelper.ReadDecimal(reader, 1);
                    DateTime saleDate = DbValueHelper.ParseDate(reader.IsDBNull(2) ? null : reader.GetString(2), DateTime.MinValue);

                    if (!IsCoveredByLegacyRanges(saleDate, legacyRanges))
                    {
                        saleIds.Add(id);
                        salesCount++;
                        totalSales += amount;
                    }
                }
            }

            using (var purchasesCmd = new SqliteCommand("SELECT Id, TotalCost, PurchaseDate FROM Purchases WHERE ClosingId IS NULL;", connection, transaction))
            using (var reader = purchasesCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    decimal cost = DbValueHelper.ReadDecimal(reader, 1);
                    DateTime pDate = DbValueHelper.ParseDate(reader.IsDBNull(2) ? null : reader.GetString(2), DateTime.MinValue);

                    if (!IsCoveredByLegacyRanges(pDate, legacyRanges))
                    {
                        purchaseIds.Add(id);
                        totalPurchases += cost;
                    }
                }
            }

            var summary = new DailyClosing
            {
                StartTime = startTime,
                EndTime = now,
                SalesCount = salesCount,
                TotalSales = totalSales,
                TotalPurchases = totalPurchases,
                NetProfit = totalSales - totalPurchases
            };

            return (summary, saleIds, purchaseIds);
        }

        public DateTime GetLastClosingTime()
        {
            using var connection = DatabaseInitializer.OpenConnection();

            using var cmd = new SqliteCommand(
                "SELECT EndTime FROM DailyClosings ORDER BY Id DESC LIMIT 1;",
                connection);

            var result = cmd.ExecuteScalar()?.ToString();
            return DbValueHelper.ParseDate(result, DateTime.MinValue);
        }

        public DailyClosing GetCurrentDaySummary()
        {
            using var connection = DatabaseInitializer.OpenConnection();
            return ComputeCurrentDay(connection).Summary;
        }

        public void CloseCurrentDay()
        {
            using var connection = DatabaseInitializer.OpenConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                var (summary, saleIds, purchaseIds) = ComputeCurrentDay(connection, transaction);

                using var cmd = new SqliteCommand(@"
                    INSERT INTO DailyClosings (StartTime, EndTime, SalesCount, TotalSales, TotalPurchases, NetProfit)
                    VALUES (@start, @end, @count, @sales, @purchases, @net);
                    SELECT last_insert_rowid();",
                    connection,
                    transaction);

                cmd.Parameters.AddWithValue("@start", DbValueHelper.FormatDate(summary.StartTime));
                cmd.Parameters.AddWithValue("@end", DbValueHelper.FormatDate(summary.EndTime));
                cmd.Parameters.AddWithValue("@count", summary.SalesCount);
                cmd.Parameters.AddWithValue("@sales", DbValueHelper.ToSqlMoney(summary.TotalSales));
                cmd.Parameters.AddWithValue("@purchases", DbValueHelper.ToSqlMoney(summary.TotalPurchases));
                cmd.Parameters.AddWithValue("@net", DbValueHelper.ToSqlMoney(summary.NetProfit));

                int closingId = Convert.ToInt32(cmd.ExecuteScalar());

                foreach (int saleId in saleIds)
                {
                    using var updSale = new SqliteCommand("UPDATE Sales SET ClosingId = @closingId WHERE Id = @id;", connection, transaction);
                    updSale.Parameters.AddWithValue("@closingId", closingId);
                    updSale.Parameters.AddWithValue("@id", saleId);
                    updSale.ExecuteNonQuery();
                }

                foreach (int purchaseId in purchaseIds)
                {
                    using var updPurchase = new SqliteCommand("UPDATE Purchases SET ClosingId = @closingId WHERE Id = @id;", connection, transaction);
                    updPurchase.Parameters.AddWithValue("@closingId", closingId);
                    updPurchase.Parameters.AddWithValue("@id", purchaseId);
                    updPurchase.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool DeleteClosing(int id, out string errorMessage)
        {
            errorMessage = string.Empty;

            using var connection = DatabaseInitializer.OpenConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                var closing = ReadAllClosings(connection, transaction).FirstOrDefault(c => c.Id == id);
                if (closing == null)
                {
                    errorMessage = "Closing record not found.";
                    transaction.Rollback();
                    return false;
                }

                var salesToDelete = new List<(int Id, int ProductId, int Quantity)>();
                var purchasesToDelete = new List<(int Id, int ProductId, int Quantity)>();

                // Prefer exact ClosingId links
                using (var selectSales = new SqliteCommand(
                    "SELECT Id, ProductId, Quantity FROM Sales WHERE ClosingId = @closingId;", connection, transaction))
                {
                    selectSales.Parameters.AddWithValue("@closingId", id);
                    using var reader = selectSales.ExecuteReader();
                    while (reader.Read())
                    {
                        salesToDelete.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
                    }
                }

                using (var selectPurchases = new SqliteCommand(
                    "SELECT Id, ProductId, Quantity FROM Purchases WHERE ClosingId = @closingId;", connection, transaction))
                {
                    selectPurchases.Parameters.AddWithValue("@closingId", id);
                    using var reader = selectPurchases.ExecuteReader();
                    while (reader.Read())
                    {
                        purchasesToDelete.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
                    }
                }

                // Legacy fallback: closings recorded before ClosingId existed
                if (salesToDelete.Count == 0 && purchasesToDelete.Count == 0 &&
                    closing.StartTime != DateTime.MinValue && closing.EndTime != DateTime.MinValue)
                {
                    using (var selectSales = new SqliteCommand(
                        "SELECT Id, ProductId, Quantity, SaleDate FROM Sales WHERE ClosingId IS NULL;", connection, transaction))
                    using (var reader = selectSales.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime sDate = DbValueHelper.ParseDate(reader.IsDBNull(3) ? null : reader.GetString(3), DateTime.MinValue);
                            if (sDate != DateTime.MinValue && sDate >= closing.StartTime && sDate <= closing.EndTime)
                            {
                                salesToDelete.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
                            }
                        }
                    }

                    using (var selectPurchases = new SqliteCommand(
                        "SELECT Id, ProductId, Quantity, PurchaseDate FROM Purchases WHERE ClosingId IS NULL;", connection, transaction))
                    using (var reader = selectPurchases.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime pDate = DbValueHelper.ParseDate(reader.IsDBNull(3) ? null : reader.GetString(3), DateTime.MinValue);
                            if (pDate != DateTime.MinValue && pDate >= closing.StartTime && pDate <= closing.EndTime)
                            {
                                purchasesToDelete.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
                            }
                        }
                    }
                }

                // Compute net stock delta per product (+soldQty restored, -purchasedQty reverted)
                var stockDeltas = new Dictionary<int, int>();
                foreach (var s in salesToDelete)
                {
                    stockDeltas[s.ProductId] = stockDeltas.GetValueOrDefault(s.ProductId) + s.Quantity;
                }
                foreach (var p in purchasesToDelete)
                {
                    stockDeltas[p.ProductId] = stockDeltas.GetValueOrDefault(p.ProductId) - p.Quantity;
                }

                // Validate stock won't go negative when reverting purchases
                foreach (var kvp in stockDeltas)
                {
                    if (kvp.Value == 0) continue;

                    using var stockCmd = new SqliteCommand("SELECT Quantity FROM Products WHERE Id = @productId;", connection, transaction);
                    stockCmd.Parameters.AddWithValue("@productId", kvp.Key);
                    var stockObj = stockCmd.ExecuteScalar();
                    if (stockObj == null || stockObj == DBNull.Value)
                    {
                        // Product was previously removed; skip stock update for it
                        continue;
                    }

                    int currentQty = Convert.ToInt32(stockObj);
                    int updatedQty = currentQty + kvp.Value;
                    if (updatedQty < 0)
                    {
                        errorMessage = $"Cannot delete closed day: reverting purchases would make stock negative for product ID {kvp.Key} (current: {currentQty}, net change: {kvp.Value}).";
                        transaction.Rollback();
                        return false;
                    }

                    using var updCmd = new SqliteCommand("UPDATE Products SET Quantity = @qty WHERE Id = @productId;", connection, transaction);
                    updCmd.Parameters.AddWithValue("@qty", updatedQty);
                    updCmd.Parameters.AddWithValue("@productId", kvp.Key);
                    updCmd.ExecuteNonQuery();
                }

                foreach (var s in salesToDelete)
                {
                    using var delSale = new SqliteCommand("DELETE FROM Sales WHERE Id = @id;", connection, transaction);
                    delSale.Parameters.AddWithValue("@id", s.Id);
                    delSale.ExecuteNonQuery();
                }

                foreach (var p in purchasesToDelete)
                {
                    using var delPurchase = new SqliteCommand("DELETE FROM Purchases WHERE Id = @id;", connection, transaction);
                    delPurchase.Parameters.AddWithValue("@id", p.Id);
                    delPurchase.ExecuteNonQuery();
                }

                using var delClosing = new SqliteCommand("DELETE FROM DailyClosings WHERE Id = @id;", connection, transaction);
                delClosing.Parameters.AddWithValue("@id", id);
                delClosing.ExecuteNonQuery();

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                errorMessage = ex.Message;
                return false;
            }
        }

        public List<DailyClosing> GetAllClosings()
        {
            using var connection = DatabaseInitializer.OpenConnection();
            return ReadAllClosings(connection);
        }

        public List<Sale> GetSalesForClosing(DailyClosing closing)
        {
            var list = new List<Sale>();
            using var connection = DatabaseInitializer.OpenConnection();

            using (var cmd = new SqliteCommand(
                "SELECT Id, ProductId, ProductName, Sku, Quantity, UnitPrice, TotalPrice, SaleDate FROM Sales WHERE ClosingId = @closingId ORDER BY Id DESC;",
                connection))
            {
                cmd.Parameters.AddWithValue("@closingId", closing.Id);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(ReadSaleRow(reader));
                }
            }

            if (list.Count > 0 || closing.StartTime == DateTime.MinValue || closing.EndTime == DateTime.MinValue)
                return list;

            // Legacy fallback for closings created before ClosingId column existed
            using (var cmd = new SqliteCommand(
                "SELECT Id, ProductId, ProductName, Sku, Quantity, UnitPrice, TotalPrice, SaleDate FROM Sales WHERE ClosingId IS NULL ORDER BY Id DESC;",
                connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    DateTime saleDate = DbValueHelper.ParseDate(reader.IsDBNull(7) ? null : reader.GetString(7), DateTime.MinValue);
                    if (saleDate != DateTime.MinValue && saleDate >= closing.StartTime && saleDate <= closing.EndTime)
                    {
                        list.Add(ReadSaleRow(reader));
                    }
                }
            }

            return list;
        }

        private static Sale ReadSaleRow(SqliteDataReader reader)
        {
            return new Sale
            {
                Id = reader.GetInt32(0),
                ProductId = reader.GetInt32(1),
                ProductName = reader.GetString(2),
                Sku = reader.GetString(3),
                Quantity = reader.GetInt32(4),
                UnitPrice = DbValueHelper.ReadDecimal(reader, 5),
                TotalPrice = DbValueHelper.ReadDecimal(reader, 6),
                SaleDate = DbValueHelper.ParseDate(reader.IsDBNull(7) ? null : reader.GetString(7), DateTime.MinValue)
            };
        }
    }
}
