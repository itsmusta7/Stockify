using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class ReportsPage : UserControl
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly SaleRepository _saleRepository = new SaleRepository();
        private readonly PurchaseRepository _purchaseRepository = new PurchaseRepository();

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

            reportTypeComboBox.Items.Clear();
            reportTypeComboBox.Items.AddRange(reportOptions);
            reportTypeComboBox.SelectedIndex = currentIdx;

            StyleGrid(reportsGrid, palette);
        }

        private void LoadSelectedReportGrid()
        {
            int selectedIndex = reportTypeComboBox.SelectedIndex;
            string query = searchTextBox.Text.Trim().ToLowerInvariant();

            reportsGrid.DataSource = null;
            reportsGrid.AutoGenerateColumns = true;

            if (selectedIndex == 0)
            {
                var sales = _saleRepository.GetAll();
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
            }
            else if (selectedIndex == 1)
            {
                var purchases = _purchaseRepository.GetAll();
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
            }
            else
            {
                var lowStock = _productRepository.GetAll()
                    .Where(p => p.Quantity <= p.MinStockLevel)
                    .ToList();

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
            reportTypeComboBox.SelectedIndexChanged += (_, _) => LoadSelectedReportGrid();
            searchTextBox.TextChanged += (_, _) => LoadSelectedReportGrid();
            exportCsvButton.Click += (_, _) => ExportCurrentReportToCsv();
        }

        private void ExportCurrentReportToCsv()
        {
            if (reportsGrid.Rows.Count == 0)
            {
                MessageBox.Show("There is no data to export.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"Stockify_Report_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            var headers = reportsGrid.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"");
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in reportsGrid.Rows)
            {
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{(c.Value?.ToString() ?? "").Replace("\"", "\"\"")}\"");
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Report exported successfully!", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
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