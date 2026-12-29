## Screenshots

### Dashboard
![Dashboard](screenshots/Dashboard.png)

### Products & Inventory
![Products](screenshots/Products.png)
![Inventory](screenshots/Inventory.png)

### Sales & Reports
![Sales](screenshots/Sales.png)
![Reports](screenshots/Reports.png)

### Purchases
![Purchases](screenshots/Purchases.png)

### Daily Closing
![Daily Closing](screenshots/DailyClosing.png)

### Settings
![Settings](screenshots/Settings.png)

---

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/itsmusta7/Stockify.git
   ```
2. Open `Stockify.slnx` in Visual Studio or run:
   ```bash
   dotnet build Stockify.slnx
   dotnet run --project Stockify/Stockify.csproj
   ```

---

## Recent Enhancements

### Data Integrity & Database
- **Exact Daily Closing links (`ClosingId`)**: Added a safe, backwards-compatible `ClosingId` column migration for `Sales` and `Purchases`, replacing the `±1s` timestamp heuristic so new transactions recorded right after closing are never misclassified.
- **Transactional Day Closing & Safe Deletion**: `CloseCurrentDay` now runs in a single SQLite transaction. Deleting a closed day computes net stock deltas per product (`+sold - purchased`), validates stock won't go negative, and restores/reverts inventory accurately.
- **Foreign Key Enforcement**: Enabled `PRAGMA foreign_keys = ON` on every connection via `DatabaseInitializer.OpenConnection()` and added `FOREIGN KEY (ProductId)` constraints with `ON DELETE RESTRICT`.
- **Safe Backup & Restore**: Added `try/catch`, SQLite integrity validation (`PRAGMA quick_check` + required table verification), and automatic rollback if restoring a database fails.
- **Complete Reset & Clear**: `Clear Sales & Purchases` and `Reset Database` now also clear `DailyClosings` (and reset `sqlite_sequence` on full reset).
- **Sale Cancellation Guard**: `CancelSale` now verifies the product still exists before restoring stock.
- **Consistent Decimal/Date Handling**: Added `DbValueHelper` for unified date parsing/formatting and rounded SQL money conversions.

### Performance & Code Quality
- **Settings Cache**: Cached preferences in memory in `SettingsPage` to avoid reading `stockify_settings.json` from disk on every grid row.
- **Shared Grid Styling**: Centralized DataGridView styling and `Font` instances in `GridStyleHelper` to eliminate code duplication and GDI+ leaks (plus fixed `hIcon` leak via `DestroyIcon` and image disposal on form close).
- **Fast In-Memory Search**: Separated data loading/theming from search filtering across `ProductsPage`, `InventoryPage`, `SalesPage`, `PurchasesPage`, and `ReportsPage`.
- **Fixed Report ComboBox Re-entrancy**: Added `_isUpdatingReportTypes` guard in `ReportsPage` to prevent spurious `SelectedIndexChanged` events during language/theme reloads.
- **Project Cleanup**: Removed broken `bin\Debug\net10.0-windows\icon.ico` reference from `Stockify.csproj`, deleted unused `Form1` files and dead `ProductsPage.AdjustStock` method, and added global unhandled exception handling in `Program.cs`.

### UI, Localization & Security
- **Enhanced Recent Activity**: Dashboard now shows the latest combined sales, purchases, and added products instead of only products.
- **Light Theme Label Contrast**: Fixed label foreground colors on `SettingsPage` for light themes (`Slate Light`, `Nordic Frost`).
- **Improved Arabic & Multi-language Support**: Localized dialog messages, grid headers, and clear labels for `DailyClosingsPage` summary metrics.
- **Safe Excel-ready CSV Export**: Exported reports now use UTF-8 with BOM (fixes Arabic characters in Excel) and neutralize CSV formula injection (`=`, `+`, `-`, `@`).
- **Default Low Stock Initialization**: `ProductsPage` now initializes the Min Stock field from the user's configured `DefaultLowStockLevel`.