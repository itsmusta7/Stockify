using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Stockify.Helpers;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class InventoryPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private List<Product> _allProducts = new List<Product>();
        private bool _isUpdatingFilters;

        public InventoryPage()
        {
            InitializeComponent();
            BindEvents();
            LoadInventory();
        }

        private void ApplyThemeAndLanguage(SettingsPage.ThemePalette palette, string lang)
        {
            this.BackColor = palette.MainBg;
            spacerPanel.BackColor = Color.Transparent;
            controlsPanel.BackColor = Color.Transparent;

            topCard.FillColor = palette.CardBg;
            topCard.BorderColor = palette.BorderColor;
            gridCard.FillColor = palette.CardBg;
            gridCard.BorderColor = palette.BorderColor;

            titleLabel.BackColor = palette.CardBg;
            titleLabel.ForeColor = palette.TextPrimary;
            gridTitleLabel.BackColor = palette.CardBg;
            gridTitleLabel.ForeColor = palette.TextPrimary;

            filterComboBox.FillColor = palette.InputBg;
            filterComboBox.ForeColor = palette.TextPrimary;
            filterComboBox.BorderColor = palette.BorderColor;
            filterComboBox.FocusedColor = palette.Accent;

            foreach (var box in new[] { searchTextBox, adjustQtyTextBox })
            {
                box.FillColor = palette.InputBg;
                box.ForeColor = palette.TextPrimary;
                box.BorderColor = palette.BorderColor;
            }

            addStockButton.FillColor = Color.FromArgb(16, 185, 129);
            removeStockButton.FillColor = Color.FromArgb(239, 68, 68);

            titleLabel.Text = SettingsPage.AppLocalization.T("Inventory Stock Control");
            gridTitleLabel.Text = SettingsPage.AppLocalization.T("Stock Levels");
            addStockButton.Text = SettingsPage.AppLocalization.T("+ Add Stock");
            removeStockButton.Text = SettingsPage.AppLocalization.T("- Remove");

            searchTextBox.PlaceholderText = lang switch
            {
                "العربية" => "بحث بالاسم أو SKU أو الفئة...",
                "Türkçe" => "Ad, SKU veya kategoriye göre ara...",
                _ => "Search by name, SKU, or category..."
            };

            adjustQtyTextBox.PlaceholderText = lang switch
            {
                "العربية" => "الكمية",
                "Türkçe" => "Miktar",
                _ => "Qty"
            };

            string[] filterOptions = lang switch
            {
                "العربية" => new[] { "كل المخزون", "مخزون منخفض", "نفد من المخزون" },
                "Türkçe" => new[] { "Tüm Stok", "Düşük Stok", "Stokta Yok" },
                _ => new[] { "All Stock", "Low Stock", "Out of Stock" }
            };

            string[] currentItems = filterComboBox.Items.Cast<object>().Select(x => x.ToString() ?? "").ToArray();
            if (!currentItems.SequenceEqual(filterOptions))
            {
                int selectedIndex = filterComboBox.SelectedIndex >= 0 ? filterComboBox.SelectedIndex : 0;
                _isUpdatingFilters = true;
                try
                {
                    filterComboBox.BeginUpdate();
                    filterComboBox.Items.Clear();
                    filterComboBox.Items.AddRange(filterOptions.Cast<object>().ToArray());
                    filterComboBox.SelectedIndex = Math.Min(selectedIndex, filterOptions.Length - 1);
                }
                finally
                {
                    filterComboBox.EndUpdate();
                    _isUpdatingFilters = false;
                }
            }
            else if (filterComboBox.SelectedIndex < 0 && filterComboBox.Items.Count > 0)
            {
                _isUpdatingFilters = true;
                try
                {
                    filterComboBox.SelectedIndex = 0;
                }
                finally
                {
                    _isUpdatingFilters = false;
                }
            }

            GridStyleHelper.ApplyStyle(inventoryGrid, palette);
        }

        public void LoadInventory()
        {
            if (_isUpdatingFilters) return;

            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);
            ApplyThemeAndLanguage(palette, prefs.Language);

            _allProducts = _productRepository.GetAll();
            ApplyFilter(prefs.Language);
        }

        private void ApplyFilter(string lang)
        {
            if (_isUpdatingFilters) return;

            var items = _allProducts;
            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            int filterIndex = filterComboBox.SelectedIndex;

            if (!string.IsNullOrWhiteSpace(query))
            {
                items = items.Where(p =>
                    p.Name.ToLowerInvariant().Contains(query) ||
                    p.Sku.ToLowerInvariant().Contains(query) ||
                    p.Category.ToLowerInvariant().Contains(query)).ToList();
            }

            if (filterIndex == 1)
            {
                items = items.Where(p => p.Quantity > 0 && p.Quantity <= p.MinStockLevel).ToList();
            }
            else if (filterIndex == 2)
            {
                items = items.Where(p => p.Quantity <= 0).ToList();
            }

            string outOfStockText = SettingsPage.AppLocalization.T("Out of Stock");
            string lowStockText = SettingsPage.AppLocalization.T("Low Stock");
            string inStockText = SettingsPage.AppLocalization.T("In Stock");

            inventoryGrid.DataSource = null;
            inventoryGrid.AutoGenerateColumns = true;
            inventoryGrid.DataSource = items.Select(p => new
            {
                p.Id,
                p.Sku,
                p.Name,
                p.Category,
                p.Quantity,
                p.MinStockLevel,
                Status = p.Quantity <= 0 ? outOfStockText : (p.Quantity <= p.MinStockLevel ? lowStockText : inStockText)
            }).ToList();

            FormatColumns(lang);
            ColorizeStatusCells(outOfStockText, lowStockText);
        }

        private void BindEvents()
        {
            searchTextBox.TextChanged += (_, _) => { if (!_isUpdatingFilters) ApplyFilter(SettingsPage.AppLocalization.CurrentLanguage); };
            filterComboBox.SelectedIndexChanged += (_, _) => { if (!_isUpdatingFilters) ApplyFilter(SettingsPage.AppLocalization.CurrentLanguage); };
            addStockButton.Click += (_, _) => AdjustSelectedStock(isAdding: true);
            removeStockButton.Click += (_, _) => AdjustSelectedStock(isAdding: false);
        }

        private void AdjustSelectedStock(bool isAdding)
        {
            string lang = SettingsPage.AppLocalization.CurrentLanguage;
            if (inventoryGrid.CurrentRow == null)
            {
                string msg = lang == "العربية" ? "اختر منتجاً من الجدول أولاً." : "Select a product from the table first.";
                MessageBox.Show(msg, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(adjustQtyTextBox.Text.Trim(), out int amount) || amount <= 0)
            {
                string msg = lang == "العربية" ? "أدخل كمية صحيحة موجبة." : "Enter a valid positive quantity.";
                MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idVal = inventoryGrid.CurrentRow.Cells["Id"]?.Value;
            var qtyVal = inventoryGrid.CurrentRow.Cells["Quantity"]?.Value;
            if (idVal == null || qtyVal == null) return;

            int productId = Convert.ToInt32(idVal);
            int currentQty = Convert.ToInt32(qtyVal);
            int newQty = isAdding ? currentQty + amount : currentQty - amount;

            if (newQty < 0)
            {
                string msg = lang == "العربية" ? "لا يمكن أن تكون كمية المخزون سالبة." : "Stock quantity cannot be negative.";
                MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_productRepository.AdjustStock(productId, newQty))
            {
                LoadInventory();
            }
        }

        private void FormatColumns(string lang)
        {
            if (inventoryGrid.Columns["Id"] != null) inventoryGrid.Columns["Id"].Visible = false;
            if (inventoryGrid.Columns["Sku"] != null) { inventoryGrid.Columns["Sku"].HeaderText = "SKU"; inventoryGrid.Columns["Sku"].FillWeight = 16; }
            if (inventoryGrid.Columns["Name"] != null)
            {
                inventoryGrid.Columns["Name"].HeaderText = lang switch
                {
                    "العربية" => "اسم المنتج",
                    "Türkçe" => "Ürün Adı",
                    _ => "Product Name"
                };
                inventoryGrid.Columns["Name"].FillWeight = 28;
            }
            if (inventoryGrid.Columns["Category"] != null)
            {
                inventoryGrid.Columns["Category"].HeaderText = lang switch
                {
                    "العربية" => "الفئة",
                    "Türkçe" => "Kategori",
                    _ => "Category"
                };
                inventoryGrid.Columns["Category"].FillWeight = 18;
            }
            if (inventoryGrid.Columns["Quantity"] != null)
            {
                inventoryGrid.Columns["Quantity"].HeaderText = lang switch
                {
                    "العربية" => "المتوفر",
                    "Türkçe" => "Stokta",
                    _ => "In Stock"
                };
                inventoryGrid.Columns["Quantity"].FillWeight = 12;
            }
            if (inventoryGrid.Columns["MinStockLevel"] != null)
            {
                inventoryGrid.Columns["MinStockLevel"].HeaderText = lang switch
                {
                    "العربية" => "الحد الأدنى",
                    "Türkçe" => "Min Stok",
                    _ => "Min Stock"
                };
                inventoryGrid.Columns["MinStockLevel"].FillWeight = 12;
            }
            if (inventoryGrid.Columns["Status"] != null)
            {
                inventoryGrid.Columns["Status"].HeaderText = lang switch
                {
                    "العربية" => "الحالة",
                    "Türkçe" => "Durum",
                    _ => "Status"
                };
                inventoryGrid.Columns["Status"].FillWeight = 14;
            }
        }

        private void ColorizeStatusCells(string outOfStockText, string lowStockText)
        {
            foreach (DataGridViewRow row in inventoryGrid.Rows)
            {
                var cell = row.Cells["Status"];
                var status = cell?.Value?.ToString();
                if (cell == null) continue;

                cell.Style.Font = GridStyleHelper.StatusBoldFont;

                if (status == outOfStockText || status == lowStockText || status == "Out of Stock" || status == "Low Stock")
                {
                    cell.Style.ForeColor = Color.FromArgb(248, 113, 113);
                    cell.Style.SelectionForeColor = Color.FromArgb(254, 202, 202);
                }
                else
                {
                    cell.Style.ForeColor = Color.FromArgb(52, 211, 153);
                    cell.Style.SelectionForeColor = Color.FromArgb(167, 243, 208);
                }
            }
        }

    }
}