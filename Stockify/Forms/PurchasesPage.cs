using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Stockify.Helpers;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class PurchasesPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly PurchaseRepository _purchaseRepository = new PurchaseRepository();
        private List<Product> _products = new List<Product>();
        private List<Purchase> _allPurchases = new List<Purchase>();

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
            _allPurchases = _purchaseRepository.GetAll();
            FilterPurchasesHistory();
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

            GridStyleHelper.ApplyStyle(purchasesGrid, palette);
        }

        private void FilterPurchasesHistory()
        {
            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            var purchases = _allPurchases;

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

            if (purchasesGrid.Columns["Id"] != null) purchasesGrid.Columns["Id"].Visible = false;
            if (purchasesGrid.Columns["Product"] != null) purchasesGrid.Columns["Product"].HeaderText = SettingsPage.AppLocalization.T("Product");
            if (purchasesGrid.Columns["Quantity"] != null) purchasesGrid.Columns["Quantity"].HeaderText = SettingsPage.AppLocalization.T("Quantity");
            if (purchasesGrid.Columns["UnitCost"] != null) purchasesGrid.Columns["UnitCost"].HeaderText = SettingsPage.AppLocalization.T("Unit Cost");
            if (purchasesGrid.Columns["Total"] != null) purchasesGrid.Columns["Total"].HeaderText = SettingsPage.AppLocalization.T("Total");
            if (purchasesGrid.Columns["Date"] != null) purchasesGrid.Columns["Date"].HeaderText = SettingsPage.AppLocalization.T("Date");
        }

        private void BindEvents()
        {
            productComboBox.SelectedIndexChanged += (_, _) => UpdateSelectedProductCost();
            qtyTextBox.TextChanged += (_, _) => RecalculateTotal();
            costTextBox.TextChanged += (_, _) => RecalculateTotal();
            searchTextBox.TextChanged += (_, _) => FilterPurchasesHistory();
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
            string lang = SettingsPage.AppLocalization.CurrentLanguage;
            if (productComboBox.SelectedItem is not Product selectedProduct)
            {
                string msg = lang == "العربية" ? "يرجى اختيار منتج." : "Please select a product.";
                MessageBox.Show(msg, "Purchases", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(qtyTextBox.Text.Trim(), out int qty) || qty <= 0)
            {
                string msg = lang == "العربية" ? "أدخل كمية صحيحة موجبة." : "Enter a valid positive quantity.";
                MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(costTextBox.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitCost) || unitCost < 0)
            {
                string msg = lang == "العربية" ? "أدخل تكلفة وحدة صحيحة." : "Enter a valid unit cost.";
                MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string okMsg = lang == "العربية" ? "تم تسجيل عملية الشراء وتحديث المخزون!" : "Purchase recorded and stock updated!";
                MessageBox.Show(okMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error, "Purchase Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CancelSelectedPurchase()
        {
            string lang = SettingsPage.AppLocalization.CurrentLanguage;
            if (purchasesGrid.CurrentRow?.Cells["Id"]?.Value == null)
            {
                string msg = lang == "العربية" ? "اختر عملية شراء من الجدول أولاً." : "Select a purchase from the table first.";
                MessageBox.Show(msg, "Purchases", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int purchaseId = Convert.ToInt32(purchasesGrid.CurrentRow.Cells["Id"].Value);
            string confirmMsg = lang == "العربية"
                ? "هل تريد إلغاء عملية الشراء وخصم كميتها من المخزون؟"
                : "Cancel this purchase and deduct its quantity from stock?";
            var confirm = MessageBox.Show(confirmMsg, "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            if (_purchaseRepository.CancelPurchase(purchaseId, out string error))
            {
                LoadData();
                string okMsg = lang == "العربية" ? "تم إلغاء الشراء وتعديل المخزون." : "Purchase cancelled and stock adjusted.";
                MessageBox.Show(okMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error, "Cancel Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}