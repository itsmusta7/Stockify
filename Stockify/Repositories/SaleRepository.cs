using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Helpers;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class SaleRepository
    {
        public List<Sale> GetAll()
        {
            var sales = new List<Sale>();

            using var connection = DatabaseInitializer.OpenConnection();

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
                    UnitPrice = DbValueHelper.ReadDecimal(reader, 5),
                    TotalPrice = DbValueHelper.ReadDecimal(reader, 6),
                    SaleDate = DbValueHelper.ParseDate(reader.IsDBNull(7) ? null : reader.GetString(7), DateTime.Now)
                });
            }

            return sales;
        }

        public bool RecordSale(Sale sale, out string errorMessage)
        {
            errorMessage = string.Empty;

            using var connection = DatabaseInitializer.OpenConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string checkSql = "SELECT Quantity FROM Products WHERE Id = @Id;";
                using var checkCmd = new SqliteCommand(checkSql, connection, transaction);
                checkCmd.Parameters.AddWithValue("@Id", sale.ProductId);

                var stockObj = checkCmd.ExecuteScalar();
                if (stockObj == null || stockObj == DBNull.Value)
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
                    INSERT INTO Sales (ProductId, ProductName, Sku, Quantity, UnitPrice, TotalPrice, SaleDate, ClosingId)
                    VALUES (@ProductId, @ProductName, @Sku, @Quantity, @UnitPrice, @TotalPrice, @SaleDate, NULL);";

                using var insertCmd = new SqliteCommand(insertSaleSql, connection, transaction);
                insertCmd.Parameters.AddWithValue("@ProductId", sale.ProductId);
                insertCmd.Parameters.AddWithValue("@ProductName", sale.ProductName);
                insertCmd.Parameters.AddWithValue("@Sku", sale.Sku);
                insertCmd.Parameters.AddWithValue("@Quantity", sale.Quantity);
                insertCmd.Parameters.AddWithValue("@UnitPrice", DbValueHelper.ToSqlMoney(sale.UnitPrice));
                insertCmd.Parameters.AddWithValue("@TotalPrice", DbValueHelper.ToSqlMoney(sale.TotalPrice));
                insertCmd.Parameters.AddWithValue("@SaleDate", DbValueHelper.FormatDate(sale.SaleDate));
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

            using var connection = DatabaseInitializer.OpenConnection();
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

                const string checkProductSql = "SELECT COUNT(1) FROM Products WHERE Id = @ProductId;";
                using var checkCmd = new SqliteCommand(checkProductSql, connection, transaction);
                checkCmd.Parameters.AddWithValue("@ProductId", productId);
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                {
                    errorMessage = "Cannot cancel sale: associated product no longer exists in inventory.";
                    transaction.Rollback();
                    return false;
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
            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = "SELECT COALESCE(SUM(TotalPrice), 0) FROM Sales;";
            using var command = new SqliteCommand(sql, connection);
            var val = command.ExecuteScalar();
            return val == null || val == DBNull.Value
                ? 0m
                : Math.Round(Convert.ToDecimal(val, System.Globalization.CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);
        }
    }
}
