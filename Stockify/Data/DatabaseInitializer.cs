using System;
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

        public static void Initialize()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", connection);
            pragmaCmd.ExecuteNonQuery();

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
                    SaleDate TEXT NOT NULL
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
                    PurchaseDate TEXT NOT NULL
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
        }
    }
}