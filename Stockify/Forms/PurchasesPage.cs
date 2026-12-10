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
    public partial class PurchasesPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly PurchaseRepository _purchaseRepository = new PurchaseRepository();
        private List<Product> _products = new List<Product>();

        public PurchasesPage()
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

            _products = _productRepository.GetAll();

            productComboBox.DataSource = null;
            productComboBox.DisplayMember = "Name";
            productComboBox.ValueMember = "Id";
            productComboBox.DataSource = _products;

            UpdateSelectedProductCost();
            LoadPurchasesHistory();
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

            foreach (var lbl in new[] { productLabel, qtyLabel, costLabel, totalLabel, totalValueLabel })
            {
                lbl.BackColor = palette.CardBg;
            }
            foreach (var lbl in new[] { productLabel, qtyLabel, costLabel, totalLabel })
            {
                lbl.ForeColor = palette.TextMuted;
            }

            productComboBox.FillColor = palette.InputBg;
            productComboBox.ForeColor = palette.TextPrimary;
            productComboBox.BorderColor = palette.BorderColor;
            productComboBox.FocusedColor = palette.Accent;

            foreach (var box in new[] { qtyTextBox, costTextBox, searchTextBox })
            {
                box.FillColor = palette.InputBg;
                box.ForeColor = palette.TextPrimary;
                box.BorderColor = palette.BorderColor;
            }

            recordPurchaseButton.FillColor = Color.FromArgb(16, 185, 129);
            cancelPurchaseButton.FillColor = Color.FromArgb(239, 68, 68);

            titleLabel.Text = SettingsPage.AppLocalization.T("New Purchase");
            gridTitleLabel.Text = SettingsPage.AppLocalization.T("Purchases History");
            recordPurchaseButton.Text = SettingsPage.AppLocalization.T("+ Add Purchase");
            cancelPurchaseButton.Text = SettingsPage.AppLocalization.T("Cancel Purchase");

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
            costLabel.Text = lang switch
            {
                "العربية" => "تكلفة الوحدة",
                "Türkçe" => "Birim Maliyet",
                _ => "Unit Cost"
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
                _ => "Search purchases by product or SKU..."
            };

            StyleGrid(purchasesGrid, palette);
        }

        private void LoadPurchasesHistory()
        {
            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            var purchases = _purchaseRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query))
            {
                purchases = purchases.Where(p =>
                    p.ProductName.ToLowerInvariant().Contains(query) ||
                    p.Sku.ToLowerInvariant().Contains(query)).ToList();
            }

            purchasesGrid.DataSource = null;
            purchasesGrid.AutoGenerateColumns = true;
            purchasesGrid.DataSource = purchases.Select(p => new
            {
                p.Id,
                p.Sku,
                Product = p.ProductName,
                p.Quantity,
                UnitCost = SettingsPage.FormatMoney(p.UnitCost),
                Total = SettingsPage.FormatMoney(p.TotalCost),
                Date = p.PurchaseDate.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            if (purchasesGrid.Columns["Id"] != null)
                purchasesGrid.Columns["Id"].Visible = false;
        }

        private void BindEvents()
        {
            productComboBox.SelectedIndexChanged += (_, _) => UpdateSelectedProductCost();
            qtyTextBox.TextChanged += (_, _) => RecalculateTotal();
            costTextBox.TextChanged += (_, _) => RecalculateTotal();
            searchTextBox.TextChanged += (_, _) => LoadPurchasesHistory();
            recordPurchaseButton.Click += (_, _) => RecordPurchase();
            cancelPurchaseButton.Click += (_, _) => CancelSelectedPurchase();
        }

        private void UpdateSelectedProductCost()
        {
            if (productComboBox.SelectedItem is Product p)
            {
                costTextBox.Text = p.PurchasePrice.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                costTextBox.Text = "0.00";
            }
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            if (int.TryParse(qtyTextBox.Text.Trim(), out int qty) && qty > 0 &&
                decimal.TryParse(costTextBox.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cost) && cost >= 0)
            {
                totalValueLabel.Text = SettingsPage.FormatMoney(qty * cost);
            }
            else
            {
                totalValueLabel.Text = SettingsPage.FormatMoney(0m);
            }
        }

        private void RecordPurchase()
        {
            if (productComboBox.SelectedItem is not Product selectedProduct)
            {
                MessageBox.Show("Please select a product.", "Purchases", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(qtyTextBox.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a valid positive quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(costTextBox.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitCost) || unitCost < 0)
            {
                MessageBox.Show("Enter a valid unit cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var purchase = new Purchase
            {
                ProductId = selectedProduct.Id,
                ProductName = selectedProduct.Name,
                Sku = selectedProduct.Sku,
                Quantity = qty,
                UnitCost = unitCost,
                TotalCost = qty * unitCost,
                PurchaseDate = DateTime.Now
            };

            if (_purchaseRepository.RecordPurchase(purchase, out string error))
            {
                qtyTextBox.Text = "1";
                LoadData();
                MessageBox.Show("Purchase recorded and stock updated!", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error, "Purchase Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CancelSelectedPurchase()
        {
            if (purchasesGrid.CurrentRow?.Cells["Id"]?.Value == null)
            {
                MessageBox.Show("Select a purchase from the table first.", "Purchases", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int purchaseId = Convert.ToInt32(purchasesGrid.CurrentRow.Cells["Id"].Value);
            var confirm = MessageBox.Show("Cancel this purchase and deduct its quantity from stock?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            if (_purchaseRepository.CancelPurchase(purchaseId, out string error))
            {
                LoadData();
                MessageBox.Show("Purchase cancelled and stock adjusted.", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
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