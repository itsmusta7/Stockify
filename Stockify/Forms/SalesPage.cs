using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class SalesPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly SaleRepository _saleRepository = new SaleRepository();
        private List<Product> _products = new List<Product>();

        public SalesPage()
        {
            InitializeComponent();
            BindEvents();
            LoadData();
        }

        public void LoadData()
        {
            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);
            ApplyThemeAndLanguage(palette, prefs.Language);

            _products = _productRepository.GetAll().Where(p => p.Quantity > 0).ToList();

            productComboBox.DataSource = null;
            productComboBox.DisplayMember = "Name";
            productComboBox.ValueMember = "Id";
            productComboBox.DataSource = _products;

            UpdateSelectedProductPrice();
            LoadSalesHistory();
        }

        private void ApplyThemeAndLanguage(SettingsPage.ThemePalette palette, string lang)
        {
            this.BackColor = palette.MainBg;
            spacerPanel.BackColor = Color.Transparent;
            actionsPanel.BackColor = Color.Transparent;
            fieldsLayout.BackColor = Color.Transparent;

            topCard.FillColor = palette.CardBg;
            topCard.BorderColor = palette.BorderColor;
            gridCard.FillColor = palette.CardBg;
            gridCard.BorderColor = palette.BorderColor;

            titleLabel.BackColor = palette.CardBg;
            titleLabel.ForeColor = palette.TextPrimary;
            gridTitleLabel.BackColor = palette.CardBg;
            gridTitleLabel.ForeColor = palette.TextPrimary;

            foreach (var lbl in new[] { productLabel, qtyLabel, priceLabel, totalLabel, totalValueLabel })
            {
                lbl.BackColor = palette.CardBg;
            }
            foreach (var lbl in new[] { productLabel, qtyLabel, priceLabel, totalLabel })
            {
                lbl.ForeColor = palette.TextMuted;
            }

            productComboBox.FillColor = palette.InputBg;
            productComboBox.ForeColor = palette.TextPrimary;
            productComboBox.BorderColor = palette.BorderColor;
            productComboBox.FocusedColor = palette.Accent;

            foreach (var box in new[] { qtyTextBox, priceTextBox, searchTextBox })
            {
                box.FillColor = palette.InputBg;
                box.ForeColor = palette.TextPrimary;
                box.BorderColor = palette.BorderColor;
            }

            completeSaleButton.FillColor = palette.Accent;
            cancelSaleButton.FillColor = Color.FromArgb(239, 68, 68);

            titleLabel.Text = SettingsPage.AppLocalization.T("New Sale");
            gridTitleLabel.Text = SettingsPage.AppLocalization.T("Sales History");
            completeSaleButton.Text = SettingsPage.AppLocalization.T("Complete Sale");
            cancelSaleButton.Text = SettingsPage.AppLocalization.T("Cancel Sale");

            productLabel.Text = lang switch
            {
                "العربية" => "المنتج",
                "Türkçe" => "Ürün",
                _ => "Product"
            };
            qtyLabel.Text = lang switch
            {
                "العربية" => "الكمية",
                "Türkçe" => "Miktar",
                _ => "Quantity"
            };
            priceLabel.Text = lang switch
            {
                "العربية" => "سعر الوحدة",
                "Türkçe" => "Birim Fiyat",
                _ => "Unit Price"
            };
            totalLabel.Text = lang switch
            {
                "العربية" => "الإجمالي",
                "Türkçe" => "Toplam",
                _ => "Total"
            };
            searchTextBox.PlaceholderText = lang switch
            {
                "العربية" => "بحث بالمنتج أو SKU...",
                "Türkçe" => "Ürün veya SKU ile ara...",
                _ => "Search sales by product or SKU..."
            };

            StyleGrid(salesGrid, palette);
        }

        private void LoadSalesHistory()
        {
            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            var sales = _saleRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query))
            {
                sales = sales.Where(s =>
                    s.ProductName.ToLowerInvariant().Contains(query) ||
                    s.Sku.ToLowerInvariant().Contains(query)).ToList();
            }

            salesGrid.DataSource = null;
            salesGrid.AutoGenerateColumns = true;
            salesGrid.DataSource = sales.Select(s => new
            {
                s.Id,
                s.Sku,
                Product = s.ProductName,
                s.Quantity,
                UnitPrice = SettingsPage.FormatMoney(s.UnitPrice),
                Total = SettingsPage.FormatMoney(s.TotalPrice),
                Date = s.SaleDate.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            if (salesGrid.Columns["Id"] != null)
                salesGrid.Columns["Id"].Visible = false;
        }

        private void BindEvents()
        {
            productComboBox.SelectedIndexChanged += (_, _) => UpdateSelectedProductPrice();
            qtyTextBox.TextChanged += (_, _) => RecalculateTotal();
            priceTextBox.TextChanged += (_, _) => RecalculateTotal();
            searchTextBox.TextChanged += (_, _) => LoadSalesHistory();
            completeSaleButton.Click += (_, _) => CompleteSale();
            cancelSaleButton.Click += (_, _) => CancelSelectedSale();
        }

        private void UpdateSelectedProductPrice()
        {
            if (productComboBox.SelectedItem is Product p)
            {
                priceTextBox.Text = p.SalePrice.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                priceTextBox.Text = "0.00";
            }
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            if (int.TryParse(qtyTextBox.Text.Trim(), out int qty) && qty > 0 &&
                decimal.TryParse(priceTextBox.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) && price >= 0)
            {
                totalValueLabel.Text = SettingsPage.FormatMoney(qty * price);
            }
            else
            {
                totalValueLabel.Text = SettingsPage.FormatMoney(0m);
            }
        }

        private void CompleteSale()
        {
            if (productComboBox.SelectedItem is not Product selectedProduct)
            {
                MessageBox.Show("Please select an available product.", "Sales", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(qtyTextBox.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a valid positive quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceTextBox.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Enter a valid unit price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sale = new Sale
            {
                ProductId = selectedProduct.Id,
                ProductName = selectedProduct.Name,
                Sku = selectedProduct.Sku,
                Quantity = qty,
                UnitPrice = unitPrice,
                TotalPrice = qty * unitPrice,
                SaleDate = DateTime.Now
            };

            if (_saleRepository.RecordSale(sale, out string error))
            {
                qtyTextBox.Text = "1";
                LoadData();
                MessageBox.Show("Sale recorded successfully!", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error, "Sale Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CancelSelectedSale()
        {
            if (salesGrid.CurrentRow?.Cells["Id"]?.Value == null)
            {
                MessageBox.Show("Select a sale from the table first.", "Sales", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int saleId = Convert.ToInt32(salesGrid.CurrentRow.Cells["Id"].Value);
            var confirm = MessageBox.Show("Cancel this sale and restore stock quantity?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            if (_saleRepository.CancelSale(saleId, out string error))
            {
                LoadData();
                MessageBox.Show("Sale cancelled and stock restored.", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error, "Cancel Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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