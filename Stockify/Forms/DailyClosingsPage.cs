using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Stockify.Models;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class DailyClosingsPage : UserControl
    {
        public event Action? DayClosed;

        private readonly DailyClosingRepository _closingRepository = new DailyClosingRepository();
        private List<DailyClosing> _allClosings = new List<DailyClosing>();

        public DailyClosingsPage()
        {
            InitializeComponent();
            BindEvents();
            LoadData();
        }

        public void LoadData()
        {
            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);

            ApplyTheme(palette);
            ApplyLanguage(prefs.Language);

            var current = _closingRepository.GetCurrentDaySummary();
            currentSalesLabel.Text = SettingsPage.FormatMoney(current.TotalSales);
            currentInfoLabel.Text = $"{current.SalesCount}  |  {SettingsPage.FormatMoney(current.TotalPurchases)}  |  {SettingsPage.FormatMoney(current.NetProfit)}";

            _allClosings = _closingRepository.GetAllClosings();
            BindGrid();
        }

        private void ApplyTheme(SettingsPage.ThemePalette palette)
        {
            this.BackColor = palette.MainBg;
            spacerPanel.BackColor = Color.Transparent;

            topCard.FillColor = palette.CardBg;
            topCard.BorderColor = palette.BorderColor;
            historyCard.FillColor = palette.CardBg;
            historyCard.BorderColor = palette.BorderColor;
            historyHeaderPanel.BackColor = palette.CardBg;

            currentDayTitleLabel.BackColor = palette.CardBg;
            currentSalesLabel.BackColor = palette.CardBg;
            currentInfoLabel.BackColor = palette.CardBg;
            historyTitleLabel.BackColor = palette.CardBg;

            currentDayTitleLabel.ForeColor = palette.TextMuted;
            currentSalesLabel.ForeColor = Color.FromArgb(52, 211, 153);
            currentInfoLabel.ForeColor = palette.TextMuted;
            historyTitleLabel.ForeColor = palette.TextPrimary;

            searchTextBox.FillColor = palette.InputBg;
            searchTextBox.ForeColor = palette.TextPrimary;
            searchTextBox.BorderColor = palette.BorderColor;
            closeDayButton.FillColor = palette.Accent;
            deleteDayButton.FillColor = Color.FromArgb(239, 68, 68);

            StyleGrid(closingsGrid, palette);
        }

        private void ApplyLanguage(string lang)
        {
            currentDayTitleLabel.Text = lang switch
            {
                "العربية" => "مبيعات اليوم الحالي",
                "Türkçe" => "Bugünkü Satışlar",
                "Español" => "Ventas de Hoy",
                "Français" => "Ventes du Jour",
                _ => "Current Day Sales"
            };

            closeDayButton.Text = lang switch
            {
                "العربية" => "+ إغلاق اليوم",
                "Türkçe" => "+ Günü Kapat",
                "Español" => "+ Cerrar Día",
                "Français" => "+ Clôturer Jour",
                _ => "+ Close Day"
            };

            deleteDayButton.Text = lang switch
            {
                "العربية" => "حذف",
                "Türkçe" => "Sil",
                "Español" => "Eliminar",
                "Français" => "Supprimer",
                _ => "Delete"
            };

            historyTitleLabel.Text = lang switch
            {
                "العربية" => "الأيام المغلقة",
                "Türkçe" => "Kapanan Günler",
                "Español" => "Días Cerrados",
                "Français" => "Jours Clôturés",
                _ => "Closed Days History"
            };

            searchTextBox.PlaceholderText = lang switch
            {
                "العربية" => "بحث بالتاريخ...",
                "Türkçe" => "Tarihe göre ara...",
                "Español" => "Buscar por fecha...",
                "Français" => "Chercher par date...",
                _ => "Search by date..."
            };
        }

        private void BindGrid()
        {
            string query = searchTextBox.Text.Trim().ToLowerInvariant();
            var filtered = _allClosings;

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = _allClosings.Where(c =>
                    c.EndTime.ToString("yyyy-MM-dd").Contains(query) ||
                    c.StartTime.ToString("yyyy-MM-dd").Contains(query)).ToList();
            }

            closingsGrid.DataSource = null;
            closingsGrid.AutoGenerateColumns = true;
            closingsGrid.DataSource = filtered.Select(c => new
            {
                c.Id,
                Date = c.EndTime.ToString("yyyy-MM-dd"),
                Start = c.StartTime.ToString("HH:mm"),
                End = c.EndTime.ToString("HH:mm"),
                Invoices = c.SalesCount,
                TotalSales = SettingsPage.FormatMoney(c.TotalSales),
                Purchases = SettingsPage.FormatMoney(c.TotalPurchases),
                NetProfit = SettingsPage.FormatMoney(c.NetProfit),
                IsNegative = c.NetProfit < 0
            }).ToList();

            if (closingsGrid.Columns["Id"] != null)
                closingsGrid.Columns["Id"].Visible = false;
            if (closingsGrid.Columns["IsNegative"] != null)
                closingsGrid.Columns["IsNegative"].Visible = false;

            foreach (DataGridViewRow row in closingsGrid.Rows)
            {
                if (row.Cells["NetProfit"] is DataGridViewCell profitCell &&
                    row.Cells["IsNegative"]?.Value is bool isNeg)
                {
                    profitCell.Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    profitCell.Style.ForeColor = isNeg ? Color.FromArgb(248, 113, 113) : Color.FromArgb(52, 211, 153);
                }
            }
        }

        private void BindEvents()
        {
            closeDayButton.Click += (_, _) => CloseCurrentDay();
            deleteDayButton.Click += (_, _) => DeleteSelectedDay();
            searchTextBox.TextChanged += (_, _) => BindGrid();
            closingsGrid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) ShowDayDetails(e.RowIndex);
            };
        }

        private void DeleteSelectedDay()
        {
            if (closingsGrid.CurrentRow == null || closingsGrid.CurrentRow.Cells["Id"]?.Value == null)
                return;

            int id = Convert.ToInt32(closingsGrid.CurrentRow.Cells["Id"].Value);
            string dateText = closingsGrid.CurrentRow.Cells["Date"]?.Value?.ToString() ?? "";
            string lang = SettingsPage.AppLocalization.CurrentLanguage;

            string confirmMsg = lang switch
            {
                "العربية" => $"هل تريد حذف سجل إغلاق اليوم ({dateText}) مع فواتيره ومشترياته؟",
                "Türkçe" => $"({dateText}) tarihli gün kapanışı ve işlemleri silinsin mi?",
                _ => $"Delete closed day ({dateText}) along with its sales and purchases?"
            };

            if (MessageBox.Show(confirmMsg, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            _closingRepository.DeleteClosing(id);
            LoadData();
            DayClosed?.Invoke();
        }

        private void CloseCurrentDay()
        {
            var current = _closingRepository.GetCurrentDaySummary();
            string lang = SettingsPage.AppLocalization.CurrentLanguage;

            string confirmMsg = lang switch
            {
                "العربية" => $"هل تريد إغلاق اليوم الحالي وتصفير العداد؟\n\nالمبيعات: {SettingsPage.FormatMoney(current.TotalSales)}\nعدد الفواتير: {current.SalesCount}",
                "Türkçe" => $"Günü kapatıp sayacı sıfırlamak istiyor musunuz?\n\nSatışlar: {SettingsPage.FormatMoney(current.TotalSales)}\nFatura: {current.SalesCount}",
                _ => $"Close current day and reset counter to 0?\n\nTotal Sales: {SettingsPage.FormatMoney(current.TotalSales)}\nInvoices: {current.SalesCount}"
            };

            if (MessageBox.Show(confirmMsg, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _closingRepository.CloseCurrentDay();
            LoadData();
            DayClosed?.Invoke();

            string doneMsg = lang switch
            {
                "العربية" => "تم إغلاق اليوم وحفظه بنجاح! بدأ يوم جديد.",
                "Türkçe" => "Gün kapatıldı ve kaydedildi! Yeni gün başladı.",
                _ => "Day closed and saved! New day started."
            };
            MessageBox.Show(doneMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowDayDetails(int rowIndex)
        {
            if (closingsGrid.Rows[rowIndex].Cells["Id"]?.Value == null) return;
            int id = Convert.ToInt32(closingsGrid.Rows[rowIndex].Cells["Id"].Value);

            var closing = _allClosings.FirstOrDefault(c => c.Id == id);
            if (closing == null) return;

            var sales = _closingRepository.GetSalesForClosing(closing.StartTime, closing.EndTime);
            var palette = SettingsPage.GetThemePalette(SettingsPage.LoadPreferences().Theme);

            using var detailsForm = new Form
            {
                Text = $"Sales on {closing.EndTime:yyyy-MM-dd} ({closing.StartTime:HH:mm} - {closing.EndTime:HH:mm})",
                Size = new Size(760, 480),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = palette.MainBg,
                ForeColor = palette.TextPrimary
            };

            var grid = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BorderStyle = BorderStyle.None
            };
            StyleGrid(grid, palette);

            grid.DataSource = sales.Select(s => new
            {
                s.Sku,
                Product = s.ProductName,
                s.Quantity,
                UnitPrice = SettingsPage.FormatMoney(s.UnitPrice),
                Total = SettingsPage.FormatMoney(s.TotalPrice),
                Time = s.SaleDate.ToString("HH:mm:ss")
            }).ToList();

            detailsForm.Controls.Add(grid);
            detailsForm.ShowDialog(this);
        }

        private void StyleGrid(Guna2DataGridView grid, SettingsPage.ThemePalette palette)
        {
            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = palette.CardBg;
            grid.DefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = palette.Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.ThemeStyle.BackColor = palette.CardBg;
            grid.ThemeStyle.GridColor = palette.BorderColor;
            grid.ThemeStyle.HeaderStyle.BackColor = palette.InputBg;
            grid.ThemeStyle.HeaderStyle.ForeColor = palette.TextMuted;
            grid.ThemeStyle.RowsStyle.BackColor = palette.CardBg;
            grid.ThemeStyle.RowsStyle.ForeColor = palette.TextPrimary;
            grid.ThemeStyle.RowsStyle.SelectionBackColor = palette.Accent;
            grid.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
        }
    }
}