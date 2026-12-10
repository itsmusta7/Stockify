# Stockify — Stock & POS Manager

**Stockify** is a modern, lightweight desktop application for managing inventory, sales, purchases, and daily closings. Built with **C# WinForms**, **Guna.UI2**, and **SQLite**, it is designed for small and medium-sized retail stores and repair shops.

---

## Features

- **Dashboard Overview**: Real-time summary cards (Total Products, Stock Quantity, Low Stock, Total Sales), recent activity log, and inventory status table.
- **Product Management**: Add, edit, delete, and search products with SKU validation, categories, purchase/sale prices, and minimum stock alerts.
- **Inventory Control**: Track stock levels, filter by status (*All Stock*, *Low Stock*, *Out of Stock*), and manually add or remove stock with validation.
- **Sales & Purchases**: Record sales and purchase transactions with automatic stock updates and safe transaction-based cancellations.
- **Daily Closings**: Monitor current day sales, close the daily period, review closed days history, and inspect period details.
- **Reports & Export**: View financial summaries (Total Sales, Total Purchases, Net Profit, Inventory Value) and export reports to **CSV**.
- **Customization & Localization**: Supports multiple themes (e.g., *Midnight Dark*, *Emerald Night*), currencies, and languages (*English*, *العربية*, *Türkçe*, *Español*, *Français*).
- **Database Management**: Built-in SQLite backup, restore, clear transactions, and reset options.

---

## Tech Stack

- **Framework**: .NET 10 (Windows Forms)
- **UI Library**: Guna.UI2.WinForms
- **Database**: SQLite (`Microsoft.Data.Sqlite` / `System.Data.SQLite`)

---

## Screenshots

### Dashboard
![Dashboard](screenshots/Dashboard.PNG)

### Products & Inventory
![Products](screenshots/Products.PNG)
![Inventory](screenshots/Inventory.PNG)

### Sales & Reports
![Sales](screenshots/Sales.PNG)
![Reports](screenshots/Reports.PNG)

### Purchases 
![Purchases](screenshots/Purchases.PNG)

### Daily Closing
![Daily Closing](screenshots/DailyClosing.PNG)

### Settings
![Settings](screenshots/Settings.PNG)

---

## Getting Started

1. Clone the repository:
   ```bash
   git clone [https://github.com/itsmusta7/Stockify.git](https://github.com/itsmusta7/Stockify.git)