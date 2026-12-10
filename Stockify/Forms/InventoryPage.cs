using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class InventoryPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly Font _statusBoldFont = new Font("Segoe UI", 9F, FontStyle.Bold);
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

            StyleGrid(inventoryGrid, palette);
        }

        public void LoadInventory()
        {
            if (_isUpdatingFilters) return;

            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);
            ApplyThemeAndLanguage(palette, prefs.Language);

            var items = _productRepository.GetAll();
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

            FormatColumns(prefs.Language);
            ColorizeStatusCells(outOfStockText, lowStockText);
        }

        private void BindEvents()
        {
            searchTextBox.TextChanged += (_, _) => { if (!_isUpdatingFilters) LoadInventory(); };
            filterComboBox.SelectedIndexChanged += (_, _) => { if (!_isUpdatingFilters) LoadInventory(); };
            addStockButton.Click += (_, _) => AdjustSelectedStock(isAdding: true);
            removeStockButton.Click += (_, _) => AdjustSelectedStock(isAdding: false);
        }

        private void AdjustSelectedStock(bool isAdding)
        {
            if (inventoryGrid.CurrentRow == null)
            {
                MessageBox.Show("Select a product from the table first.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(adjustQtyTextBox.Text.Trim(), out int amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid positive quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Stock quantity cannot be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                cell.Style.Font = _statusBoldFont;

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

        private void StyleGrid(Guna2DataGridView grid, SettingsPage.ThemePalette palette)
        {
            Color selectionBg = palette.Accent;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = palette.CardBg;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = palette.BorderColor;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ScrollBars = ScrollBars.Vertical;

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