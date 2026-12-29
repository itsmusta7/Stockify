using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Helpers;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class DashboardSummary
    {
        public int TotalProducts { get; set; }
        public int TotalStockQuantity { get; set; }
        public int LowStockCount { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public decimal TotalInventoryCost { get; set; }
    }

    public class ProductRepository
    {
        public List<Product> GetAll()
        {
            var products = new List<Product>();

            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = @"
                SELECT Id, Name, Sku, Category, PurchasePrice, SalePrice, Quantity, MinStockLevel, CreatedAt
                FROM Products
                ORDER BY Id DESC;";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Sku = reader.GetString(2),
                    Category = reader.GetString(3),
                    PurchasePrice = DbValueHelper.ReadDecimal(reader, 4),
                    SalePrice = DbValueHelper.ReadDecimal(reader, 5),
                    Quantity = reader.GetInt32(6),
                    MinStockLevel = reader.GetInt32(7),
                    CreatedAt = DbValueHelper.ParseDate(reader.IsDBNull(8) ? null : reader.GetString(8), DateTime.Now)
                });
            }

            return products;
        }

        public bool SkuExists(string sku, int? excludeId = null)
        {
            using var connection = DatabaseInitializer.OpenConnection();

            string sql = excludeId.HasValue
                ? "SELECT COUNT(1) FROM Products WHERE LOWER(Sku) = LOWER(@Sku) AND Id <> @Id;"
                : "SELECT COUNT(1) FROM Products WHERE LOWER(Sku) = LOWER(@Sku);";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Sku", sku.Trim());
            if (excludeId.HasValue)
            {
                command.Parameters.AddWithValue("@Id", excludeId.Value);
            }

            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public int Add(Product product)
        {
            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = @"
                INSERT INTO Products (Name, Sku, Category, PurchasePrice, SalePrice, Quantity, MinStockLevel, CreatedAt)
                VALUES (@Name, @Sku, @Category, @PurchasePrice, @SalePrice, @Quantity, @MinStockLevel, @CreatedAt);
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", product.Name.Trim());
            command.Parameters.AddWithValue("@Sku", product.Sku.Trim());
            command.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(product.Category) ? "General" : product.Category.Trim());
            command.Parameters.AddWithValue("@PurchasePrice", DbValueHelper.ToSqlMoney(product.PurchasePrice));
            command.Parameters.AddWithValue("@SalePrice", DbValueHelper.ToSqlMoney(product.SalePrice));
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@MinStockLevel", product.MinStockLevel);
            command.Parameters.AddWithValue("@CreatedAt", DbValueHelper.FormatDate(product.CreatedAt));

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool Update(Product product)
        {
            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = @"
                UPDATE Products
                SET Name = @Name,
                    Sku = @Sku,
                    Category = @Category,
                    PurchasePrice = @PurchasePrice,
                    SalePrice = @SalePrice,
                    Quantity = @Quantity,
                    MinStockLevel = @MinStockLevel
                WHERE Id = @Id;";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", product.Id);
            command.Parameters.AddWithValue("@Name", product.Name.Trim());
            command.Parameters.AddWithValue("@Sku", product.Sku.Trim());
            command.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(product.Category) ? "General" : product.Category.Trim());
            command.Parameters.AddWithValue("@PurchasePrice", DbValueHelper.ToSqlMoney(product.PurchasePrice));
            command.Parameters.AddWithValue("@SalePrice", DbValueHelper.ToSqlMoney(product.SalePrice));
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@MinStockLevel", product.MinStockLevel);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = "DELETE FROM Products WHERE Id = @Id;";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool HasTransactions(int productId)
        {
            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = @"
                SELECT (SELECT COUNT(1) FROM Sales WHERE ProductId = @Id)
                     + (SELECT COUNT(1) FROM Purchases WHERE ProductId = @Id);";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", productId);
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public bool AdjustStock(int productId, int newQuantity)
        {
            if (newQuantity < 0) return false;

            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = "UPDATE Products SET Quantity = @Quantity WHERE Id = @Id;";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Quantity", newQuantity);
            command.Parameters.AddWithValue("@Id", productId);

            return command.ExecuteNonQuery() > 0;
        }

        public DashboardSummary GetDashboardSummary()
        {
            var summary = new DashboardSummary();

            using var connection = DatabaseInitializer.OpenConnection();

            const string sql = @"
                SELECT
                    COUNT(*),
                    COALESCE(SUM(Quantity), 0),
                    COALESCE(SUM(CASE WHEN Quantity <= MinStockLevel THEN 1 ELSE 0 END), 0),
                    COALESCE(SUM(Quantity * SalePrice), 0),
                    COALESCE(SUM(Quantity * PurchasePrice), 0)
                FROM Products;";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                summary.TotalProducts = reader.GetInt32(0);
                summary.TotalStockQuantity = reader.GetInt32(1);
                summary.LowStockCount = reader.GetInt32(2);
                summary.TotalInventoryValue = DbValueHelper.ReadDecimal(reader, 3);
                summary.TotalInventoryCost = DbValueHelper.ReadDecimal(reader, 4);
            }

            return summary;
        }
    }
}
