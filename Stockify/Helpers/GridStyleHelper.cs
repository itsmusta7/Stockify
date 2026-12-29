using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Stockify.Forms;

namespace Stockify.Helpers
{
    internal static class GridStyleHelper
    {
        public static readonly Font HeaderFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font StatusBoldFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        public static void ApplyStyle(DataGridView grid, SettingsPage.ThemePalette palette, bool applyLayoutDefaults = true)
        {
            Color selectionBg = palette.Accent;

            if (applyLayoutDefaults)
            {
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.AllowUserToResizeRows = false;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.BorderStyle = BorderStyle.None;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersHeight = 38;
                grid.EnableHeadersVisualStyles = false;
                grid.ReadOnly = true;
                grid.RowHeadersVisible = false;
                grid.RowTemplate.Height = 36;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.ScrollBars = ScrollBars.Vertical;
            }

            grid.BackgroundColor = palette.CardBg;
            grid.GridColor = palette.BorderColor;

            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = palette.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.DefaultCellStyle.BackColor = palette.CardBg;
            grid.DefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = selectionBg;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.Font = BodyFont;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = selectionBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            if (grid is Guna2DataGridView gunaGrid)
            {
                gunaGrid.ThemeStyle.BackColor = palette.CardBg;
                gunaGrid.ThemeStyle.GridColor = palette.BorderColor;
                gunaGrid.ThemeStyle.HeaderStyle.BackColor = palette.InputBg;
                gunaGrid.ThemeStyle.HeaderStyle.ForeColor = palette.TextMuted;
                gunaGrid.ThemeStyle.RowsStyle.BackColor = palette.CardBg;
                gunaGrid.ThemeStyle.RowsStyle.ForeColor = palette.TextPrimary;
                gunaGrid.ThemeStyle.RowsStyle.SelectionBackColor = selectionBg;
                gunaGrid.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            }
        }
    }
}
