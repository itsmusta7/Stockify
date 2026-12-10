using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class PurchaseRepository
    {
        private const string SqlDateFormat = "yyyy-MM-dd HH:mm:ss";

        private static DateTime ParseDate(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DateTime.Now;
            return DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt)
                ? dt.ToLocalTime()
                : DateTime.Now;
        }

        public List<Purchase> GetAll()
        {
            var purchases = new List<Purchase>();

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT Id, ProductId, ProductName, Sku, Quantity, UnitCost, TotalCost, PurchaseDate
                FROM Purchases
                ORDER BY Id DESC;";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                purchases.Add(new Purchase
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Sku = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitCost = Convert.ToDecimal(reader.GetValue(5), CultureInfo.InvariantCulture),
                    TotalCost = Convert.ToDecimal(reader.GetValue(6), CultureInfo.InvariantCulture),
                    PurchaseDate = ParseDate(reader.IsDBNull(7) ? null : reader.GetString(7))
                });
            }

            return purchases;
        }

        public bool RecordPurchase(Purchase purchase, out string errorMessage)
        {
            errorMessage = string.Empty;

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string checkSql = "SELECT COUNT(1) FROM Products WHERE Id = @Id;";
                using var checkCmd = new SqliteCommand(checkSql, connection, transaction);
                checkCmd.Parameters.AddWithValue("@Id", purchase.ProductId);

                if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                {
                    errorMessage = "Product not found.";
                    transaction.Rollback();
                    return false;
                }

                const string updateStockSql = @"
                    UPDATE Products
                    SET Quantity = Quantity + @Qty,
                        PurchasePrice = @UnitCost
                    WHERE Id = @Id;";

                using var updateCmd = new SqliteCommand(updateStockSql, connection, transaction);
                updateCmd.Parameters.AddWithValue("@Qty", purchase.Quantity);
                updateCmd.Parameters.AddWithValue("@UnitCost", Convert.ToDouble(purchase.UnitCost, CultureInfo.InvariantCulture));
                updateCmd.Parameters.AddWithValue("@Id", purchase.ProductId);
                updateCmd.ExecuteNonQuery();

                const string insertSql = @"
                    INSERT INTO Purchases (ProductId, ProductName, Sku, Quantity, UnitCost, TotalCost, PurchaseDate)
                    VALUES (@ProductId, @ProductName, @Sku, @Quantity, @UnitCost, @TotalCost, @PurchaseDate);";

                using var insertCmd = new SqliteCommand(insertSql, connection, transaction);
                insertCmd.Parameters.AddWithValue("@ProductId", purchase.ProductId);
                insertCmd.Parameters.AddWithValue("@ProductName", purchase.ProductName);
                insertCmd.Parameters.AddWithValue("@Sku", purchase.Sku);
                insertCmd.Parameters.AddWithValue("@Quantity", purchase.Quantity);
                insertCmd.Parameters.AddWithValue("@UnitCost", Convert.ToDouble(purchase.UnitCost, CultureInfo.InvariantCulture));
                insertCmd.Parameters.AddWithValue("@TotalCost", Convert.ToDouble(purchase.TotalCost, CultureInfo.InvariantCulture));
                insertCmd.Parameters.AddWithValue("@PurchaseDate", purchase.PurchaseDate.ToString(SqlDateFormat, CultureInfo.InvariantCulture));
                insertCmd.ExecuteNonQuery();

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

        public bool CancelPurchase(int purchaseId, out string errorMessage)
        {
            errorMessage = string.Empty;

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string getSql = "SELECT ProductId, Quantity FROM Purchases WHERE Id = @Id;";
                using var getCmd = new SqliteCommand(getSql, connection, transaction);
                getCmd.Parameters.AddWithValue("@Id", purchaseId);

                int productId;
                int qty;

                using (var reader = getCmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        errorMessage = "Purchase record not found.";
                        transaction.Rollback();
                        return false;
                    }

                    productId = reader.GetInt32(0);
                    qty = reader.GetInt32(1);
                }

                const string currentStockSql = "SELECT Quantity FROM Products WHERE Id = @ProductId;";
                using var stockCmd = new SqliteCommand(currentStockSql, connection, transaction);
                stockCmd.Parameters.AddWithValue("@ProductId", productId);
                var stockObj = stockCmd.ExecuteScalar();

                if (stockObj == null)
                {
                    errorMessage = "Cannot cancel purchase: associated product no longer exists in inventory.";
                    transaction.Rollback();
                    return false;
                }

                int currentStock = Convert.ToInt32(stockObj);
                if (currentStock < qty)
                {
                    errorMessage = $"Cannot cancel purchase: current stock ({currentStock}) is less than purchased quantity ({qty}).";
                    transaction.Rollback();
                    return false;
                }

                const string deductStockSql = "UPDATE Products SET Quantity = Quantity - @Qty WHERE Id = @ProductId;";
                using var deductCmd = new SqliteCommand(deductStockSql, connection, transaction);
                deductCmd.Parameters.AddWithValue("@Qty", qty);
                deductCmd.Parameters.AddWithValue("@ProductId", productId);
                deductCmd.ExecuteNonQuery();

                const string deleteSql = "DELETE FROM Purchases WHERE Id = @Id;";
                using var deleteCmd = new SqliteCommand(deleteSql, connection, transaction);
                deleteCmd.Parameters.AddWithValue("@Id", purchaseId);
                deleteCmd.ExecuteNonQuery();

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

        public decimal GetTotalPurchasesAmount()
        {
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = "SELECT COALESCE(SUM(TotalCost), 0) FROM Purchases;";
            using var command = new SqliteCommand(sql, connection);
            var val = command.ExecuteScalar();
            return val == null || val == DBNull.Value
                ? 0m
                : Convert.ToDecimal(val, CultureInfo.InvariantCulture);
        }
    }
}