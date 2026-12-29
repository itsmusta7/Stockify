using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Stockify.Data
{
    public static class DatabaseInitializer
    {
        public static string DbFilePath { get; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "stockify.db");

        public static string ConnectionString { get; } =
            $"Data Source={DbFilePath}";

        public static SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", connection);
            pragmaCmd.ExecuteNonQuery();

            return connection;
        }

        public static void Initialize()
        {
            using var connection = OpenConnection();

            using var cmdProducts = new SqliteCommand(@"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Sku TEXT NOT NULL UNIQUE,
                    Name TEXT NOT NULL,
                    Category TEXT NOT NULL DEFAULT 'General',
                    PurchasePrice REAL NOT NULL DEFAULT 0,
                    SalePrice REAL NOT NULL DEFAULT 0,
                    Quantity INTEGER NOT NULL DEFAULT 0,
                    MinStockLevel INTEGER NOT NULL DEFAULT 5,
                    CreatedAt TEXT NOT NULL
                );", connection);
            cmdProducts.ExecuteNonQuery();

            using var cmdSales = new SqliteCommand(@"
                CREATE TABLE IF NOT EXISTS Sales (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    ProductName TEXT NOT NULL,
                    Sku TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    TotalPrice REAL NOT NULL,
                    SaleDate TEXT NOT NULL,
                    ClosingId INTEGER NULL,
                    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE RESTRICT
                );", connection);
            cmdSales.ExecuteNonQuery();

            using var cmdPurchases = new SqliteCommand(@"
                CREATE TABLE IF NOT EXISTS Purchases (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    ProductName TEXT NOT NULL,
                    Sku TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitCost REAL NOT NULL,
                    TotalCost REAL NOT NULL,
                    PurchaseDate TEXT NOT NULL,
                    ClosingId INTEGER NULL,
                    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE RESTRICT
                );", connection);
            cmdPurchases.ExecuteNonQuery();

            using var cmdClosings = new SqliteCommand(@"
                CREATE TABLE IF NOT EXISTS DailyClosings (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StartTime TEXT NOT NULL,
                    EndTime TEXT NOT NULL,
                    SalesCount INTEGER NOT NULL,
                    TotalSales REAL NOT NULL,
                    TotalPurchases REAL NOT NULL,
                    NetProfit REAL NOT NULL
                );", connection);
            cmdClosings.ExecuteNonQuery();

            EnsureColumnExists(connection, "Sales", "ClosingId", "INTEGER NULL");
            EnsureColumnExists(connection, "Purchases", "ClosingId", "INTEGER NULL");

            using var idxSales = new SqliteCommand(
                "CREATE INDEX IF NOT EXISTS IX_Sales_ClosingId ON Sales(ClosingId);", connection);
            idxSales.ExecuteNonQuery();

            using var idxPurchases = new SqliteCommand(
                "CREATE INDEX IF NOT EXISTS IX_Purchases_ClosingId ON Purchases(ClosingId);", connection);
            idxPurchases.ExecuteNonQuery();
        }

        public static bool IsValidDatabase(string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                errorMessage = "Database file does not exist.";
                return false;
            }

            try
            {
                var builder = new SqliteConnectionStringBuilder
                {
                    DataSource = filePath,
                    Mode = SqliteOpenMode.ReadOnly,
                    Pooling = false
                };

                using var connection = new SqliteConnection(builder.ConnectionString);
                connection.Open();

                using (var checkCmd = new SqliteCommand("PRAGMA quick_check;", connection))
                {
                    string? checkResult = checkCmd.ExecuteScalar()?.ToString();
                    if (!string.Equals(checkResult, "ok", StringComparison.OrdinalIgnoreCase))
                    {
                        errorMessage = "The selected database file is corrupted.";
                        return false;
                    }
                }

                var tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var tblCmd = new SqliteCommand("SELECT name FROM sqlite_master WHERE type = 'table';", connection))
                using (var reader = tblCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tables.Add(reader.GetString(0));
                    }
                }

                string[] required = { "Products", "Sales", "Purchases" };
                foreach (string req in required)
                {
                    if (!tables.Contains(req))
                    {
                        errorMessage = $"Invalid Stockify database: missing table '{req}'.";
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Invalid SQLite database: {ex.Message}";
                return false;
            }
        }

        private static void EnsureColumnExists(SqliteConnection connection, string tableName, string columnName, string definition)
        {
            using var pragmaCmd = new SqliteCommand($"PRAGMA table_info({tableName});", connection);
            using var reader = pragmaCmd.ExecuteReader();
            while (reader.Read())
            {
                if (string.Equals(reader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase))
                    return;
            }

            using var alterCmd = new SqliteCommand($"ALTER TABLE {tableName} ADD COLUMN {columnName} {definition};", connection);
            alterCmd.ExecuteNonQuery();
        }
    }
}
