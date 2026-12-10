using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.Sqlite;
using Stockify.Data;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class ProductsPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private int? _selectedId;

        public ProductsPage()
        {
            InitializeComponent();
            BindEvents();
            LoadProducts();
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

        private void ApplyThemeAndLanguage(SettingsPage.ThemePalette palette, string lang)
        {
            this.BackColor = palette.MainBg;
            spacerPanel.BackColor = Color.Transparent;
            actionsPanel.BackColor = Color.Transparent;
            fieldsLayout.BackColor = Color.Transparent;

            editorCard.FillColor = palette.CardBg;
            editorCard.BorderColor = palette.BorderColor;
            gridCard.FillColor = palette.CardBg;
            gridCard.BorderColor = palette.BorderColor;

            editorTitleLabel.BackColor = palette.CardBg;
            editorTitleLabel.ForeColor = palette.TextPrimary;
            gridTitleLabel.BackColor = palette.CardBg;
            gridTitleLabel.ForeColor = palette.TextPrimary;

            foreach (var lbl in new[]
                     {
                         nameLabel, skuLabel, categoryLabel,
                         buyPriceLabel, sellPriceLabel, qtyLabel, minStockLabel
                     })
            {
                lbl.BackColor = palette.CardBg;
                lbl.ForeColor = palette.TextMuted;
            }

            foreach (var box in new[]
                     {
                         nameTextBox, skuTextBox, categoryTextBox,
                         buyPriceTextBox, sellPriceTextBox, qtyTextBox, minStockTextBox,
                         searchTextBox
                     })
            {
                box.FillColor = palette.InputBg;
                box.ForeColor = palette.TextPrimary;
                box.BorderColor = palette.BorderColor;
            }

            addButton.FillColor = palette.Accent;
            updateButton.FillColor = Color.FromArgb(16, 185, 129);
            deleteButton.FillColor = Color.FromArgb(239, 68, 68);
            clearButton.FillColor = palette.IsDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(100, 116, 139);

            editorTitleLabel.Text = SettingsPage.AppLocalization.T("Manage Products");
            gridTitleLabel.Text = SettingsPage.AppLocalization.T("Stored Products");

            addButton.Text = SettingsPage.AppLocalization.T("+ Add");
            updateButton.Text = SettingsPage.AppLocalization.T("Update");
            deleteButton.Text = SettingsPage.AppLocalization.T("Delete");
            clearButton.Text = SettingsPage.AppLocalization.T("Clear");

            nameLabel.Text = lang switch
            {
                "العربية" => "اسم المنتج",
                "Türkçe" => "Ürün Adı",
                "Español" => "Nombre",
                "Français" => "Nom",
                _ => "Product Name"
            };
            skuLabel.Text = "SKU";
            categoryLabel.Text = lang switch
            {
                "العربية" => "الفئة",
                "Türkçe" => "Kategori",
                "Español" => "Categoría",
                "Français" => "Catégorie",
                _ => "Category"
            };
            buyPriceLabel.Text = lang switch
            {
                "العربية" => "سعر الشراء",
                "Türkçe" => "Alış Fiyatı",
                "Español" => "Precio Compra",
                "Français" => "Prix Achat",
                _ => "Buy Price"
            };
            sellPriceLabel.Text = lang switch
            {
                "العربية" => "سعر البيع",
                "Türkçe" => "Satış Fiyatı",
                "Español" => "Precio Venta",
                "Français" => "Prix Vente",
                _ => "Sale Price"
            };
            qtyLabel.Text = lang switch
            {
                "العربية" => "الكمية",
                "Türkçe" => "Miktar",
                "Español" => "Cantidad",
                "Français" => "Quantité",
                _ => "Quantity"
            };
            minStockLabel.Text = lang switch
            {
                "العربية" => "الحد الأدنى",
                "Türkçe" => "Min Stok",
                "Español" => "Stock Mín.",
                "Français" => "Stock Min.",
                _ => "Min Stock"
            };
            searchTextBox.PlaceholderText = lang switch
            {
                "العربية" => "بحث بالاسم أو SKU أو الفئة...",
                "Türkçe" => "Ad, SKU veya kategoriye göre ara...",
                "Español" => "Buscar por nombre, SKU o categoría...",
                "Français" => "Rechercher par nom, SKU ou catégorie...",
                _ => "Search by name, SKU, or category..."
            };

            StyleGrid(productsGrid, palette);
        }

        public void LoadProducts()
        {
            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);
            ApplyThemeAndLanguage(palette, prefs.Language);

            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            var items = _productRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query))
            {
                items = items.Where(p =>
                    p.Name.ToLowerInvariant().Contains(query) ||
                    p.Sku.ToLowerInvariant().Contains(query) ||
                    p.Category.ToLowerInvariant().Contains(query)).ToList();
            }

            productsGrid.DataSource = null;
            productsGrid.AutoGenerateColumns = true;
            productsGrid.DataSource = items;
            FormatGridColumns(productsGrid, prefs.Language);
            productsGrid.Refresh();
        }

        private void BindEvents()
        {
            productsGrid.SelectionChanged += (_, _) => FillFromRow(productsGrid.CurrentRow);
            productsGrid.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < productsGrid.Rows.Count)
                {
                    FillFromRow(productsGrid.Rows[e.RowIndex]);
                }
            };

            addButton.Click += (_, _) =>
            {
                if (!ReadProduct(out var product) || product == null) return;

                if (_productRepository.SkuExists(product.Sku))
                {
                    MessageBox.Show("A product with this SKU already exists.", "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    _productRepository.Add(product);
                    ClearForm();
                    LoadProducts();
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
                {
                    MessageBox.Show("SKU must be unique.", "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            updateButton.Click += (_, _) =>
            {
                if (_selectedId == null)
                {
                    MessageBox.Show("Select a product from the table first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!ReadProduct(out var product) || product == null) return;

                if (_productRepository.SkuExists(product.Sku, _selectedId.Value))
                {
                    MessageBox.Show("Another product already uses this SKU.", "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    if (_productRepository.Update(product))
                    {
                        LoadProducts();
                        MessageBox.Show("Product updated.", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            deleteButton.Click += (_, _) =>
            {
                if (_selectedId == null)
                {
                    MessageBox.Show("Select a product from the table first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show($"Delete '{nameTextBox.Text}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                try
                {
                    if (_productRepository.Delete(_selectedId.Value))
                    {
                        ClearForm();
                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to delete product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            clearButton.Click += (_, _) => ClearForm();
            searchTextBox.TextChanged += (_, _) => LoadProducts();
        }

        private void FillFromRow(DataGridViewRow? row)
        {
            if (row?.DataBoundItem is Product p)
            {
                _selectedId = p.Id;
                nameTextBox.Text = p.Name;
                skuTextBox.Text = p.Sku;
                categoryTextBox.Text = p.Category;
                buyPriceTextBox.Text = p.PurchasePrice.ToString("0.00", CultureInfo.InvariantCulture);
                sellPriceTextBox.Text = p.SalePrice.ToString("0.00", CultureInfo.InvariantCulture);
                qtyTextBox.Text = p.Quantity.ToString(CultureInfo.InvariantCulture);
                minStockTextBox.Text = p.MinStockLevel.ToString(CultureInfo.InvariantCulture);
            }
        }

        private static bool TryParseDecimalFlexible(string input, out decimal value)
        {
            string normalized = input.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private bool ReadProduct(out Product? product)
        {
            product = null;

            if (string.IsNullOrWhiteSpace(nameTextBox.Text) || string.IsNullOrWhiteSpace(skuTextBox.Text))
            {
                MessageBox.Show("Please enter Product Name and SKU.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!TryParseDecimalFlexible(buyPriceTextBox.Text, out decimal buyPrice) || buyPrice < 0 ||
                !TryParseDecimalFlexible(sellPriceTextBox.Text, out decimal sellPrice) || sellPrice < 0 ||
                !int.TryParse(qtyTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty) || qty < 0 ||
                !int.TryParse(minStockTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int minStock) || minStock < 0)
            {
                MessageBox.Show("Please enter valid non-negative numbers for prices and quantities.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            product = new Product
            {
                Id = _selectedId ?? 0,
                Name = nameTextBox.Text.Trim(),
                Sku = skuTextBox.Text.Trim(),
                Category = string.IsNullOrWhiteSpace(categoryTextBox.Text) ? "General" : categoryTextBox.Text.Trim(),
                PurchasePrice = buyPrice,
                SalePrice = sellPrice,
                Quantity = qty,
                MinStockLevel = minStock
            };
            return true;
        }

        private void ClearForm()
        {
            int defaultMin = SettingsPage.LoadPreferences().DefaultLowStockLevel;
            _selectedId = null;
            nameTextBox.Clear();
            skuTextBox.Clear();
            categoryTextBox.Clear();
            buyPriceTextBox.Text = "0.00";
            sellPriceTextBox.Text = "0.00";
            qtyTextBox.Text = "0";
            minStockTextBox.Text = defaultMin.ToString(CultureInfo.InvariantCulture);
            productsGrid.ClearSelection();
        }

        private void FormatGridColumns(DataGridView grid, string lang)
        {
            if (grid.Columns["Id"] != null) grid.Columns["Id"].Visible = false;
            if (grid.Columns["CreatedAt"] != null) grid.Columns["CreatedAt"].Visible = false;

            if (grid.Columns["Name"] != null)
            {
                grid.Columns["Name"].HeaderText = lang switch
                {
                    "العربية" => "المنتج",
                    "Türkçe" => "Ürün Adı",
                    _ => "Product Name"
                };
                grid.Columns["Name"].FillWeight = 28;
            }
            if (grid.Columns["Sku"] != null) { grid.Columns["Sku"].HeaderText = "SKU"; grid.Columns["Sku"].FillWeight = 16; }
            if (grid.Columns["Category"] != null)
            {
                grid.Columns["Category"].HeaderText = lang switch
                {
                    "العربية" => "الفئة",
                    "Türkçe" => "Kategori",
                    _ => "Category"
                };
                grid.Columns["Category"].FillWeight = 16;
            }
            if (grid.Columns["PurchasePrice"] != null)
            {
                grid.Columns["PurchasePrice"].HeaderText = lang switch
                {
                    "العربية" => "سعر الشراء",
                    "Türkçe" => "Alış Fiyatı",
                    _ => "Buy Price"
                };
                grid.Columns["PurchasePrice"].DefaultCellStyle.Format = "N2";
                grid.Columns["PurchasePrice"].FillWeight = 13;
            }
            if (grid.Columns["SalePrice"] != null)
            {
                grid.Columns["SalePrice"].HeaderText = lang switch
                {
                    "العربية" => "سعر البيع",
                    "Türkçe" => "Satış Fiyatı",
                    _ => "Sale Price"
                };
                grid.Columns["SalePrice"].DefaultCellStyle.Format = "N2";
                grid.Columns["SalePrice"].FillWeight = 13;
            }
            if (grid.Columns["Quantity"] != null)
            {
                grid.Columns["Quantity"].HeaderText = lang switch
                {
                    "العربية" => "الكمية",
                    "Türkçe" => "Miktar",
                    _ => "Qty"
                };
                grid.Columns["Quantity"].FillWeight = 10;
            }
            if (grid.Columns["MinStockLevel"] != null)
            {
                grid.Columns["MinStockLevel"].HeaderText = lang switch
                {
                    "العربية" => "الحد الأدنى",
                    "Türkçe" => "Min Stok",
                    _ => "Min Stock"
                };
                grid.Columns["MinStockLevel"].FillWeight = 12;
            }
        }

        private void StyleGrid(Guna2DataGridView grid, SettingsPage.ThemePalette palette)
        {
            Color selectionBg = palette.Accent;

            grid.BackgroundColor = palette.CardBg;
            grid.GridColor = palette.BorderColor;

            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = palette.TextMuted;

            grid.DefaultCellStyle.BackColor = palette.CardBg;
            grid.DefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = selectionBg;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = selectionBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            grid.ThemeStyle.BackColor = palette.CardBg;
            grid.ThemeStyle.GridColor = palette.BorderColor;
            grid.ThemeStyle.HeaderStyle.BackColor = palette.InputBg;
            grid.ThemeStyle.HeaderStyle.ForeColor = palette.TextMuted;
            grid.ThemeStyle.RowsStyle.BackColor = palette.CardBg;
            grid.ThemeStyle.RowsStyle.ForeColor = palette.TextPrimary;
            grid.ThemeStyle.RowsStyle.SelectionBackColor = selectionBg;
            grid.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
        }
    }
}