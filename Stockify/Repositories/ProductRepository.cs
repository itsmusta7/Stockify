using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Models;

namespace Stockify.Repositories
{
    public class DashboardSummary
    {
        public int TotalProducts { get; set; }
        public int TotalStockQuantity { get; set; }
        public int LowStockCount { get; set; }
        public decimal TotalInventoryValue { get; set; }
    }

    public class ProductRepository
    {
        private const string SqlDateFormat = "yyyy-MM-dd HH:mm:ss";

        private static DateTime ParseDate(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DateTime.Now;
            return DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt)
                ? dt.ToLocalTime()
                : DateTime.Now;
        }

        public List<Product> GetAll()
        {
            var products = new List<Product>();

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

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
                    PurchasePrice = Convert.ToDecimal(reader.GetValue(4), CultureInfo.InvariantCulture),
                    SalePrice = Convert.ToDecimal(reader.GetValue(5), CultureInfo.InvariantCulture),
                    Quantity = reader.GetInt32(6),
                    MinStockLevel = reader.GetInt32(7),
                    CreatedAt = ParseDate(reader.IsDBNull(8) ? null : reader.GetString(8))
                });
            }

            return products;
        }

        public bool SkuExists(string sku, int? excludeId = null)
        {
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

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
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = @"
                INSERT INTO Products (Name, Sku, Category, PurchasePrice, SalePrice, Quantity, MinStockLevel, CreatedAt)
                VALUES (@Name, @Sku, @Category, @PurchasePrice, @SalePrice, @Quantity, @MinStockLevel, @CreatedAt);
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", product.Name.Trim());
            command.Parameters.AddWithValue("@Sku", product.Sku.Trim());
            command.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(product.Category) ? "General" : product.Category.Trim());
            command.Parameters.AddWithValue("@PurchasePrice", Convert.ToDouble(product.PurchasePrice, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@SalePrice", Convert.ToDouble(product.SalePrice, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@MinStockLevel", product.MinStockLevel);
            command.Parameters.AddWithValue("@CreatedAt", product.CreatedAt.ToString(SqlDateFormat, CultureInfo.InvariantCulture));

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool Update(Product product)
        {
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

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
            command.Parameters.AddWithValue("@PurchasePrice", Convert.ToDouble(product.PurchasePrice, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@SalePrice", Convert.ToDouble(product.SalePrice, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@MinStockLevel", product.MinStockLevel);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = "DELETE FROM Products WHERE Id = @Id;";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool AdjustStock(int productId, int newQuantity)
        {
            if (newQuantity < 0) return false;

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = "UPDATE Products SET Quantity = @Quantity WHERE Id = @Id;";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Quantity", newQuantity);
            command.Parameters.AddWithValue("@Id", productId);

            return command.ExecuteNonQuery() > 0;
        }

        public DashboardSummary GetDashboardSummary()
        {
            var summary = new DashboardSummary();

            using var connection = new SqliteConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT
                    COUNT(*),
                    COALESCE(SUM(Quantity), 0),
                    COALESCE(SUM(CASE WHEN Quantity <= MinStockLevel THEN 1 ELSE 0 END), 0),
                    COALESCE(SUM(Quantity * SalePrice), 0)
                FROM Products;";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                summary.TotalProducts = reader.GetInt32(0);
                summary.TotalStockQuantity = reader.GetInt32(1);
                summary.LowStockCount = reader.GetInt32(2);
                summary.TotalInventoryValue = Convert.ToDecimal(reader.GetValue(3), CultureInfo.InvariantCulture);
            }

            return summary;
        }
    }
}