using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class SaleRepository
    {
        private const string SqlDateFormat = "yyyy-MM-dd HH:mm:ss";

        private static DateTime ParseDate(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DateTime.Now;
            return DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt)
                ? dt.ToLocalTime()
                : DateTime.Now;
        }

        public List<Sale> GetAll()
        {
            var sales = new List<Sale>();

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT Id, ProductId, ProductName, Sku, Quantity, UnitPrice, TotalPrice, SaleDate
                FROM Sales
                ORDER BY Id DESC;";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                sales.Add(new Sale
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Sku = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = Convert.ToDecimal(reader.GetValue(5), CultureInfo.InvariantCulture),
                    TotalPrice = Convert.ToDecimal(reader.GetValue(6), CultureInfo.InvariantCulture),
                    SaleDate = ParseDate(reader.IsDBNull(7) ? null : reader.GetString(7))
                });
            }

            return sales;
        }

        public bool RecordSale(Sale sale, out string errorMessage)
        {
            errorMessage = string.Empty;

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string checkSql = "SELECT Quantity FROM Products WHERE Id = @Id;";
                using var checkCmd = new SqliteCommand(checkSql, connection, transaction);
                checkCmd.Parameters.AddWithValue("@Id", sale.ProductId);

                var stockObj = checkCmd.ExecuteScalar();
                if (stockObj == null)
                {
                    errorMessage = "Product not found.";
                    transaction.Rollback();
                    return false;
                }

                int availableQty = Convert.ToInt32(stockObj);
                if (sale.Quantity > availableQty)
                {
                    errorMessage = $"Insufficient stock. Available: {availableQty}";
                    transaction.Rollback();
                    return false;
                }

                const string updateStockSql = "UPDATE Products SET Quantity = Quantity - @Qty WHERE Id = @Id;";
                using var updateCmd = new SqliteCommand(updateStockSql, connection, transaction);
                updateCmd.Parameters.AddWithValue("@Qty", sale.Quantity);
                updateCmd.Parameters.AddWithValue("@Id", sale.ProductId);
                updateCmd.ExecuteNonQuery();

                const string insertSaleSql = @"
                    INSERT INTO Sales (ProductId, ProductName, Sku, Quantity, UnitPrice, TotalPrice, SaleDate)
                    VALUES (@ProductId, @ProductName, @Sku, @Quantity, @UnitPrice, @TotalPrice, @SaleDate);";

                using var insertCmd = new SqliteCommand(insertSaleSql, connection, transaction);
                insertCmd.Parameters.AddWithValue("@ProductId", sale.ProductId);
                insertCmd.Parameters.AddWithValue("@ProductName", sale.ProductName);
                insertCmd.Parameters.AddWithValue("@Sku", sale.Sku);
                insertCmd.Parameters.AddWithValue("@Quantity", sale.Quantity);
                insertCmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDouble(sale.UnitPrice, CultureInfo.InvariantCulture));
                insertCmd.Parameters.AddWithValue("@TotalPrice", Convert.ToDouble(sale.TotalPrice, CultureInfo.InvariantCulture));
                insertCmd.Parameters.AddWithValue("@SaleDate", sale.SaleDate.ToString(SqlDateFormat, CultureInfo.InvariantCulture));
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

        public bool CancelSale(int saleId, out string errorMessage)
        {
            errorMessage = string.Empty;

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string getSaleSql = "SELECT ProductId, Quantity FROM Sales WHERE Id = @SaleId;";
                using var getCmd = new SqliteCommand(getSaleSql, connection, transaction);
                getCmd.Parameters.AddWithValue("@SaleId", saleId);

                int productId;
                int qty;

                using (var reader = getCmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        errorMessage = "Sale record not found.";
                        transaction.Rollback();
                        return false;
                    }

                    productId = reader.GetInt32(0);
                    qty = reader.GetInt32(1);
                }

                const string restoreStockSql = "UPDATE Products SET Quantity = Quantity + @Qty WHERE Id = @ProductId;";
                using var restoreCmd = new SqliteCommand(restoreStockSql, connection, transaction);
                restoreCmd.Parameters.AddWithValue("@Qty", qty);
                restoreCmd.Parameters.AddWithValue("@ProductId", productId);
                restoreCmd.ExecuteNonQuery();

                const string deleteSaleSql = "DELETE FROM Sales WHERE Id = @SaleId;";
                using var deleteCmd = new SqliteCommand(deleteSaleSql, connection, transaction);
                deleteCmd.Parameters.AddWithValue("@SaleId", saleId);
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

        public decimal GetTotalSalesAmount()
        {
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = "SELECT COALESCE(SUM(TotalPrice), 0) FROM Sales;";
            using var command = new SqliteCommand(sql, connection);
            var val = command.ExecuteScalar();
            return val == null || val == DBNull.Value
                ? 0m
                : Convert.ToDecimal(val, CultureInfo.InvariantCulture);
        }
    }
}