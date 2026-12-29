using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using Stockify.Helpers;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class ProductsPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private List<Product> _allProducts = new List<Product>();
        private int? _selectedId;

        public ProductsPage()
        {
            InitializeComponent();
            minStockTextBox.Text = SettingsPage.LoadPreferences().DefaultLowStockLevel.ToString(CultureInfo.InvariantCulture);
            BindEvents();
            LoadProducts();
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

            GridStyleHelper.ApplyStyle(productsGrid, palette);
        }

        public void LoadProducts()
        {
            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);
            ApplyThemeAndLanguage(palette, prefs.Language);

            _allProducts = _productRepository.GetAll();
            ApplySearchFilter(prefs.Language);
        }

        private void ApplySearchFilter(string lang)
        {
            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            var items = _allProducts;

            if (!string.IsNullOrWhiteSpace(query))
            {
                items = _allProducts.Where(p =>
                    p.Name.ToLowerInvariant().Contains(query) ||
                    p.Sku.ToLowerInvariant().Contains(query) ||
                    p.Category.ToLowerInvariant().Contains(query)).ToList();
            }

            productsGrid.DataSource = null;
            productsGrid.AutoGenerateColumns = true;
            productsGrid.DataSource = items;
            FormatGridColumns(productsGrid, lang);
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
                string lang = SettingsPage.AppLocalization.CurrentLanguage;
                if (!ReadProduct(out var product) || product == null) return;

                if (_productRepository.SkuExists(product.Sku))
                {
                    string dupMsg = lang == "العربية" ? "يوجد منتج آخر بنفس رمز SKU." : "A product with this SKU already exists.";
                    MessageBox.Show(dupMsg, "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    string dupMsg = lang == "العربية" ? "يجب أن يكون رمز SKU فريداً." : "SKU must be unique.";
                    MessageBox.Show(dupMsg, "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    string errMsg = lang == "العربية" ? $"فشل إضافة المنتج: {ex.Message}" : $"Failed to add product: {ex.Message}";
                    MessageBox.Show(errMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            updateButton.Click += (_, _) =>
            {
                string lang = SettingsPage.AppLocalization.CurrentLanguage;
                if (_selectedId == null)
                {
                    string selMsg = lang == "العربية" ? "اختر منتجاً من الجدول أولاً." : "Select a product from the table first.";
                    MessageBox.Show(selMsg, "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!ReadProduct(out var product) || product == null) return;

                if (_productRepository.SkuExists(product.Sku, _selectedId.Value))
                {
                    string dupMsg = lang == "العربية" ? "منتج آخر يستخدم رمز SKU هذا بالفعل." : "Another product already uses this SKU.";
                    MessageBox.Show(dupMsg, "Duplicate SKU", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    if (_productRepository.Update(product))
                    {
                        LoadProducts();
                        string okMsg = lang == "العربية" ? "تم تحديث المنتج بنجاح." : "Product updated.";
                        MessageBox.Show(okMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    string errMsg = lang == "العربية" ? $"فشل تحديث المنتج: {ex.Message}" : $"Failed to update product: {ex.Message}";
                    MessageBox.Show(errMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            deleteButton.Click += (_, _) =>
            {
                string lang = SettingsPage.AppLocalization.CurrentLanguage;
                if (_selectedId == null)
                {
                    string selMsg = lang == "العربية" ? "اختر منتجاً من الجدول أولاً." : "Select a product from the table first.";
                    MessageBox.Show(selMsg, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_productRepository.HasTransactions(_selectedId.Value))
                {
                    string linkedMsg = lang == "العربية"
                        ? "لا يمكن حذف هذا المنتج لوجود فواتير مبيعات أو مشتريات مرتبطة به."
                        : "Cannot delete this product because it has linked sales or purchase records.";
                    MessageBox.Show(linkedMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string confirmMsg = lang == "العربية" ? $"هل تريد حذف '{nameTextBox.Text}'؟" : $"Delete '{nameTextBox.Text}'?";
                var result = MessageBox.Show(confirmMsg, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                try
                {
                    if (_productRepository.Delete(_selectedId.Value))
                    {
                        ClearForm();
                        LoadProducts();
                    }
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
                {
                    string linkedMsg = lang == "العربية"
                        ? "لا يمكن حذف هذا المنتج لوجود فواتير مبيعات أو مشتريات مرتبطة به."
                        : "Cannot delete this product because it has linked sales or purchase records.";
                    MessageBox.Show(linkedMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    string errMsg = lang == "العربية" ? $"فشل حذف المنتج: {ex.Message}" : $"Failed to delete product: {ex.Message}";
                    MessageBox.Show(errMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            clearButton.Click += (_, _) => ClearForm();
            searchTextBox.TextChanged += (_, _) => ApplySearchFilter(SettingsPage.AppLocalization.CurrentLanguage);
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

            string lang = SettingsPage.AppLocalization.CurrentLanguage;
            if (string.IsNullOrWhiteSpace(nameTextBox.Text) || string.IsNullOrWhiteSpace(skuTextBox.Text))
            {
                string msg = lang == "العربية" ? "يرجى إدخال اسم المنتج ورمز SKU." : "Please enter Product Name and SKU.";
                MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!TryParseDecimalFlexible(buyPriceTextBox.Text, out decimal buyPrice) || buyPrice < 0 ||
                !TryParseDecimalFlexible(sellPriceTextBox.Text, out decimal sellPrice) || sellPrice < 0 ||
                !int.TryParse(qtyTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty) || qty < 0 ||
                !int.TryParse(minStockTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int minStock) || minStock < 0)
            {
                string msg = lang == "العربية"
                    ? "يرجى إدخال أرقام صحيحة غير سالبة للأسعار والكميات."
                    : "Please enter valid non-negative numbers for prices and quantities.";
                MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    }
}