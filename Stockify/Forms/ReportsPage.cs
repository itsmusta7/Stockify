using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Stockify.Helpers;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class ReportsPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly SaleRepository _saleRepository = new SaleRepository();
        private readonly PurchaseRepository _purchaseRepository = new PurchaseRepository();

        private List<Sale> _cachedSales = new List<Sale>();
        private List<Purchase> _cachedPurchases = new List<Purchase>();
        private List<Product> _cachedLowStock = new List<Product>();
        private bool _isUpdatingReportTypes;

        public ReportsPage()
        {
            InitializeComponent();
            reportTypeComboBox.SelectedIndex = 0;
            BindEvents();
            LoadReports();
        }

        public void LoadReports()
        {
            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);
            ApplyThemeAndLanguage(palette, prefs.Language);

            decimal totalSales = _saleRepository.GetTotalSalesAmount();
            decimal totalPurchases = _purchaseRepository.GetTotalPurchasesAmount();
            decimal net = totalSales - totalPurchases;
            var summary = _productRepository.GetDashboardSummary();

            salesValueLabel.Text = SettingsPage.FormatMoney(totalSales);
            purchasesValueLabel.Text = SettingsPage.FormatMoney(totalPurchases);
            profitValueLabel.Text = SettingsPage.FormatMoney(net);
            profitValueLabel.ForeColor = net >= 0 ? Color.FromArgb(52, 211, 153) : Color.FromArgb(248, 113, 113);
            inventoryValueLabel.Text = SettingsPage.FormatMoney(summary.TotalInventoryValue);

            _cachedSales = _saleRepository.GetAll();
            _cachedPurchases = _purchaseRepository.GetAll();
            _cachedLowStock = _productRepository.GetAll().Where(p => p.Quantity <= p.MinStockLevel).ToList();

            LoadSelectedReportGrid();
        }

        private void ApplyThemeAndLanguage(SettingsPage.ThemePalette palette, string lang)
        {
            this.BackColor = palette.MainBg;
            spacerPanel.BackColor = Color.Transparent;
            statsLayout.BackColor = Color.Transparent;
            toolbarPanel.BackColor = Color.Transparent;

            foreach (var card in new[] { salesCard, purchasesCard, profitCard, inventoryCard })
            {
                card.FillColor = palette.CardBg;
            }
            gridCard.FillColor = palette.CardBg;
            gridCard.BorderColor = palette.BorderColor;

            foreach (var lbl in new[] { salesTitleLabel, purchasesTitleLabel, profitTitleLabel, inventoryTitleLabel })
            {
                lbl.BackColor = palette.CardBg;
                lbl.ForeColor = palette.TextMuted;
            }
            foreach (var valLbl in new[] { salesValueLabel, purchasesValueLabel, profitValueLabel, inventoryValueLabel })
            {
                valLbl.BackColor = palette.CardBg;
            }

            reportTypeComboBox.FillColor = palette.InputBg;
            reportTypeComboBox.ForeColor = palette.TextPrimary;
            reportTypeComboBox.BorderColor = palette.BorderColor;
            reportTypeComboBox.FocusedColor = palette.Accent;

            searchTextBox.FillColor = palette.InputBg;
            searchTextBox.ForeColor = palette.TextPrimary;
            searchTextBox.BorderColor = palette.BorderColor;
            exportCsvButton.FillColor = palette.Accent;

            salesTitleLabel.Text = SettingsPage.AppLocalization.T("Total Sales");
            purchasesTitleLabel.Text = SettingsPage.AppLocalization.T("Total Purchases");
            profitTitleLabel.Text = SettingsPage.AppLocalization.T("Net (Sales - Purchases)");
            inventoryTitleLabel.Text = SettingsPage.AppLocalization.T("Inventory Value");
            exportCsvButton.Text = SettingsPage.AppLocalization.T("Export CSV");

            searchTextBox.PlaceholderText = lang switch
            {
                "العربية" => "تصفية التقرير...",
                "Türkçe" => "Raporu filtrele...",
                _ => "Filter report..."
            };

            int currentIdx = reportTypeComboBox.SelectedIndex >= 0 ? reportTypeComboBox.SelectedIndex : 0;
            string[] reportOptions = lang switch
            {
                "العربية" => new[] { "تقرير المبيعات", "تقرير المشتريات", "تقرير المخزون المنخفض" },
                "Türkçe" => new[] { "Satış Raporu", "Alış Raporu", "Düşük Stok Raporu" },
                _ => new[] { "Sales Report", "Purchases Report", "Low Stock Report" }
            };

            string[] currentItems = reportTypeComboBox.Items.Cast<object>().Select(x => x.ToString() ?? "").ToArray();
            if (!currentItems.SequenceEqual(reportOptions))
            {
                _isUpdatingReportTypes = true;
                try
                {
                    reportTypeComboBox.BeginUpdate();
                    reportTypeComboBox.Items.Clear();
                    reportTypeComboBox.Items.AddRange(reportOptions.Cast<object>().ToArray());
                    reportTypeComboBox.SelectedIndex = Math.Min(currentIdx, reportOptions.Length - 1);
                }
                finally
                {
                    reportTypeComboBox.EndUpdate();
                    _isUpdatingReportTypes = false;
                }
            }

            GridStyleHelper.ApplyStyle(reportsGrid, palette);
        }

        private void LoadSelectedReportGrid()
        {
            if (_isUpdatingReportTypes) return;

            int selectedIndex = reportTypeComboBox.SelectedIndex;
            string query = searchTextBox.Text.Trim().ToLowerInvariant();

            reportsGrid.DataSource = null;
            reportsGrid.AutoGenerateColumns = true;

            if (selectedIndex == 0)
            {
                var sales = _cachedSales;
                if (!string.IsNullOrWhiteSpace(query))
                {
                    sales = sales.Where(s =>
                        s.ProductName.ToLowerInvariant().Contains(query) ||
                        s.Sku.ToLowerInvariant().Contains(query)).ToList();
                }

                reportsGrid.DataSource = sales.Select(s => new
                {
                    s.Sku,
                    Product = s.ProductName,
                    s.Quantity,
                    UnitPrice = SettingsPage.FormatMoney(s.UnitPrice),
                    Total = SettingsPage.FormatMoney(s.TotalPrice),
                    Date = s.SaleDate.ToString("yyyy-MM-dd HH:mm")
                }).ToList();

                if (reportsGrid.Columns["Product"] != null) reportsGrid.Columns["Product"].HeaderText = SettingsPage.AppLocalization.T("Product");
                if (reportsGrid.Columns["Quantity"] != null) reportsGrid.Columns["Quantity"].HeaderText = SettingsPage.AppLocalization.T("Quantity");
                if (reportsGrid.Columns["UnitPrice"] != null) reportsGrid.Columns["UnitPrice"].HeaderText = SettingsPage.AppLocalization.T("Unit Price");
                if (reportsGrid.Columns["Total"] != null) reportsGrid.Columns["Total"].HeaderText = SettingsPage.AppLocalization.T("Total");
                if (reportsGrid.Columns["Date"] != null) reportsGrid.Columns["Date"].HeaderText = SettingsPage.AppLocalization.T("Date");
            }
            else if (selectedIndex == 1)
            {
                var purchases = _cachedPurchases;
                if (!string.IsNullOrWhiteSpace(query))
                {
                    purchases = purchases.Where(p =>
                        p.ProductName.ToLowerInvariant().Contains(query) ||
                        p.Sku.ToLowerInvariant().Contains(query)).ToList();
                }

                reportsGrid.DataSource = purchases.Select(p => new
                {
                    p.Sku,
                    Product = p.ProductName,
                    p.Quantity,
                    UnitCost = SettingsPage.FormatMoney(p.UnitCost),
                    Total = SettingsPage.FormatMoney(p.TotalCost),
                    Date = p.PurchaseDate.ToString("yyyy-MM-dd HH:mm")
                }).ToList();

                if (reportsGrid.Columns["Product"] != null) reportsGrid.Columns["Product"].HeaderText = SettingsPage.AppLocalization.T("Product");
                if (reportsGrid.Columns["Quantity"] != null) reportsGrid.Columns["Quantity"].HeaderText = SettingsPage.AppLocalization.T("Quantity");
                if (reportsGrid.Columns["UnitCost"] != null) reportsGrid.Columns["UnitCost"].HeaderText = SettingsPage.AppLocalization.T("Unit Cost");
                if (reportsGrid.Columns["Total"] != null) reportsGrid.Columns["Total"].HeaderText = SettingsPage.AppLocalization.T("Total");
                if (reportsGrid.Columns["Date"] != null) reportsGrid.Columns["Date"].HeaderText = SettingsPage.AppLocalization.T("Date");
            }
            else
            {
                var lowStock = _cachedLowStock;

                if (!string.IsNullOrWhiteSpace(query))
                {
                    lowStock = lowStock.Where(p =>
                        p.Name.ToLowerInvariant().Contains(query) ||
                        p.Sku.ToLowerInvariant().Contains(query) ||
                        p.Category.ToLowerInvariant().Contains(query)).ToList();
                }

                reportsGrid.DataSource = lowStock.Select(p => new
                {
                    p.Sku,
                    p.Name,
                    p.Category,
                    InStock = p.Quantity,
                    MinStock = p.MinStockLevel,
                    Status = p.Quantity <= 0
                        ? SettingsPage.AppLocalization.T("Out of Stock")
                        : SettingsPage.AppLocalization.T("Low Stock")
                }).ToList();
            }
        }

        private void BindEvents()
        {
            reportTypeComboBox.SelectedIndexChanged += (_, _) => { if (!_isUpdatingReportTypes) LoadSelectedReportGrid(); };
            searchTextBox.TextChanged += (_, _) => { if (!_isUpdatingReportTypes) LoadSelectedReportGrid(); };
            exportCsvButton.Click += (_, _) => ExportCurrentReportToCsv();
        }

        private static string EscapeCsvCell(string? value)
        {
            string text = value ?? string.Empty;
            // Guard against Excel CSV formula injection
            if (text.Length > 0 && (text[0] == '=' || text[0] == '+' || text[0] == '-' || text[0] == '@' || text[0] == '\t' || text[0] == '\r'))
            {
                text = "'" + text;
            }
            return $"\"{text.Replace("\"", "\"\"")}\"";
        }

        private void ExportCurrentReportToCsv()
        {
            string lang = SettingsPage.AppLocalization.CurrentLanguage;
            if (reportsGrid.Rows.Count == 0)
            {
                string emptyMsg = lang == "العربية" ? "لا توجد بيانات للتصدير." : "There is no data to export.";
                MessageBox.Show(emptyMsg, "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"Stockify_Report_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                var headers = reportsGrid.Columns.Cast<DataGridViewColumn>().Select(c => EscapeCsvCell(c.HeaderText));
                sb.AppendLine(string.Join(",", headers));

                foreach (DataGridViewRow row in reportsGrid.Rows)
                {
                    var cells = row.Cells.Cast<DataGridViewCell>().Select(c => EscapeCsvCell(c.Value?.ToString()));
                    sb.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                string okMsg = lang == "العربية" ? "تم تصدير التقرير بنجاح!" : "Report exported successfully!";
                MessageBox.Show(okMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}