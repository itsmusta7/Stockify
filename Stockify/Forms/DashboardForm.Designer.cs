using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            sidebarPanel = new Guna2Panel();
            settingsButton = new Guna2Button();
            dailyClosingsButton = new Guna2Button();
            reportsButton = new Guna2Button();
            purchasesButton = new Guna2Button();
            salesButton = new Guna2Button();
            inventoryButton = new Guna2Button();
            productsButton = new Guna2Button();
            dashboardButton = new Guna2Button();
            brandSubtitleLabel = new Label();
            brandTitleLabel = new Label();
            headerPanel = new Guna2Panel();
            pageTitleLabel = new Label();
            contentPanel = new Panel();
            dashboardDetailsTableLayoutPanel = new TableLayoutPanel();
            recentActivityPanel = new Guna2Panel();
            recentActivityDataGridView = new Guna2DataGridView();
            recentActivityTitleLabel = new Label();
            inventoryOverviewPanel = new Guna2Panel();
            inventoryOverviewDataGridView = new Guna2DataGridView();
            inventoryOverviewTitleLabel = new Label();
            statsTableLayoutPanel = new TableLayoutPanel();
            totalProductsCard = new Guna2Panel();
            stockQuantityCard = new Guna2Panel();
            lowStockCard = new Guna2Panel();
            totalSalesCard = new Guna2Panel();
            totalProductsValueLabel = new Label();
            totalProductsTitleLabel = new Label();
            stockQuantityValueLabel = new Label();
            stockQuantityTitleLabel = new Label();
            lowStockValueLabel = new Label();
            lowStockTitleLabel = new Label();
            totalSalesValueLabel = new Label();
            totalSalesTitleLabel = new Label();

            sidebarPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            dashboardDetailsTableLayoutPanel.SuspendLayout();
            recentActivityPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)recentActivityDataGridView).BeginInit();
            inventoryOverviewPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inventoryOverviewDataGridView).BeginInit();
            statsTableLayoutPanel.SuspendLayout();
            totalProductsCard.SuspendLayout();
            stockQuantityCard.SuspendLayout();
            lowStockCard.SuspendLayout();
            totalSalesCard.SuspendLayout();
            SuspendLayout();

            // sidebarPanel
            sidebarPanel.Controls.Add(settingsButton);
            sidebarPanel.Controls.Add(dailyClosingsButton);
            sidebarPanel.Controls.Add(reportsButton);
            sidebarPanel.Controls.Add(purchasesButton);
            sidebarPanel.Controls.Add(salesButton);
            sidebarPanel.Controls.Add(inventoryButton);
            sidebarPanel.Controls.Add(productsButton);
            sidebarPanel.Controls.Add(dashboardButton);
            sidebarPanel.Controls.Add(brandSubtitleLabel);
            sidebarPanel.Controls.Add(brandTitleLabel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.FillColor = Color.FromArgb(15, 23, 42);
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Padding = new Padding(12, 16, 12, 12);
            sidebarPanel.Size = new Size(220, 760);
            sidebarPanel.TabIndex = 2;

            ConfigureNavButton(settingsButton, "settingsButton", "Settings", 0);
            ConfigureNavButton(dailyClosingsButton, "dailyClosingsButton", "Daily Closings", 1);
            ConfigureNavButton(reportsButton, "reportsButton", "Reports", 2);
            ConfigureNavButton(purchasesButton, "purchasesButton", "Purchases", 3);
            ConfigureNavButton(salesButton, "salesButton", "Sales", 4);
            ConfigureNavButton(inventoryButton, "inventoryButton", "Inventory", 5);
            ConfigureNavButton(productsButton, "productsButton", "Products", 6);
            ConfigureNavButton(dashboardButton, "dashboardButton", "Dashboard", 7);

            // brandSubtitleLabel
            brandSubtitleLabel.Dock = DockStyle.Top;
            brandSubtitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            brandSubtitleLabel.ForeColor = Color.FromArgb(129, 140, 248);
            brandSubtitleLabel.Location = new Point(12, 52);
            brandSubtitleLabel.Name = "brandSubtitleLabel";
            brandSubtitleLabel.Size = new Size(196, 26);
            brandSubtitleLabel.TabIndex = 8;
            brandSubtitleLabel.Text = "STOCK MANAGER";

            // brandTitleLabel
            brandTitleLabel.Dock = DockStyle.Top;
            brandTitleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            brandTitleLabel.ForeColor = Color.White;
            brandTitleLabel.Location = new Point(12, 16);
            brandTitleLabel.Name = "brandTitleLabel";
            brandTitleLabel.Size = new Size(196, 36);
            brandTitleLabel.TabIndex = 9;
            brandTitleLabel.Text = "Stockify";

            // headerPanel
            headerPanel.BackColor = Color.FromArgb(15, 23, 42);
            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.FillColor = Color.FromArgb(15, 23, 42);
            headerPanel.Location = new Point(220, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(24, 14, 24, 14);
            headerPanel.Size = new Size(1060, 66);
            headerPanel.TabIndex = 1;

            // pageTitleLabel
            pageTitleLabel.Dock = DockStyle.Fill;
            pageTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            pageTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            pageTitleLabel.Location = new Point(24, 14);
            pageTitleLabel.Name = "pageTitleLabel";
            pageTitleLabel.Size = new Size(1012, 38);
            pageTitleLabel.TabIndex = 0;
            pageTitleLabel.Text = "Dashboard";
            pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

            // contentPanel
            contentPanel.BackColor = Color.FromArgb(15, 23, 42);
            contentPanel.Controls.Add(dashboardDetailsTableLayoutPanel);
            contentPanel.Controls.Add(statsTableLayoutPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 66);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(20);
            contentPanel.Size = new Size(1060, 694);
            contentPanel.TabIndex = 0;

            // dashboardDetailsTableLayoutPanel
            dashboardDetailsTableLayoutPanel.ColumnCount = 2;
            dashboardDetailsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            dashboardDetailsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            dashboardDetailsTableLayoutPanel.Controls.Add(recentActivityPanel, 0, 0);
            dashboardDetailsTableLayoutPanel.Controls.Add(inventoryOverviewPanel, 1, 0);
            dashboardDetailsTableLayoutPanel.Dock = DockStyle.Fill;
            dashboardDetailsTableLayoutPanel.Location = new Point(20, 135);
            dashboardDetailsTableLayoutPanel.Margin = new Padding(0, 18, 0, 0);
            dashboardDetailsTableLayoutPanel.Name = "dashboardDetailsTableLayoutPanel";
            dashboardDetailsTableLayoutPanel.RowCount = 1;
            dashboardDetailsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            dashboardDetailsTableLayoutPanel.Size = new Size(1020, 539);
            dashboardDetailsTableLayoutPanel.TabIndex = 0;

            // recentActivityPanel
            recentActivityPanel.BorderColor = Color.FromArgb(51, 65, 85);
            recentActivityPanel.BorderRadius = 14;
            recentActivityPanel.BorderThickness = 1;
            recentActivityPanel.Controls.Add(recentActivityDataGridView);
            recentActivityPanel.Controls.Add(recentActivityTitleLabel);
            recentActivityPanel.Dock = DockStyle.Fill;
            recentActivityPanel.FillColor = Color.FromArgb(18, 25, 39);
            recentActivityPanel.Location = new Point(0, 0);
            recentActivityPanel.Margin = new Padding(0, 0, 10, 0);
            recentActivityPanel.Name = "recentActivityPanel";
            recentActivityPanel.Padding = new Padding(16, 14, 16, 14);
            recentActivityPanel.Size = new Size(418, 539);
            recentActivityPanel.TabIndex = 0;

            // recentActivityDataGridView
            recentActivityDataGridView.AllowUserToAddRows = false;
            recentActivityDataGridView.AllowUserToDeleteRows = false;
            recentActivityDataGridView.AllowUserToResizeRows = false;
            recentActivityDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            recentActivityDataGridView.Dock = DockStyle.Fill;
            recentActivityDataGridView.Location = new Point(16, 46);
            recentActivityDataGridView.Name = "recentActivityDataGridView";
            recentActivityDataGridView.ReadOnly = true;
            recentActivityDataGridView.RowHeadersVisible = false;
            recentActivityDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recentActivityDataGridView.Size = new Size(386, 479);
            recentActivityDataGridView.TabIndex = 0;

            // recentActivityTitleLabel
            recentActivityTitleLabel.Dock = DockStyle.Top;
            recentActivityTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            recentActivityTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            recentActivityTitleLabel.Location = new Point(16, 14);
            recentActivityTitleLabel.Name = "recentActivityTitleLabel";
            recentActivityTitleLabel.Size = new Size(386, 32);
            recentActivityTitleLabel.TabIndex = 1;
            recentActivityTitleLabel.Text = "Recent Activity";

            // inventoryOverviewPanel
            inventoryOverviewPanel.BorderColor = Color.FromArgb(51, 65, 85);
            inventoryOverviewPanel.BorderRadius = 14;
            inventoryOverviewPanel.BorderThickness = 1;
            inventoryOverviewPanel.Controls.Add(inventoryOverviewDataGridView);
            inventoryOverviewPanel.Controls.Add(inventoryOverviewTitleLabel);
            inventoryOverviewPanel.Dock = DockStyle.Fill;
            inventoryOverviewPanel.FillColor = Color.FromArgb(18, 25, 39);
            inventoryOverviewPanel.Location = new Point(438, 0);
            inventoryOverviewPanel.Margin = new Padding(10, 0, 0, 0);
            inventoryOverviewPanel.Name = "inventoryOverviewPanel";
            inventoryOverviewPanel.Padding = new Padding(16, 14, 16, 14);
            inventoryOverviewPanel.Size = new Size(582, 539);
            inventoryOverviewPanel.TabIndex = 1;

            // inventoryOverviewDataGridView
            inventoryOverviewDataGridView.AllowUserToAddRows = false;
            inventoryOverviewDataGridView.AllowUserToDeleteRows = false;
            inventoryOverviewDataGridView.AllowUserToResizeRows = false;
            inventoryOverviewDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            inventoryOverviewDataGridView.Dock = DockStyle.Fill;
            inventoryOverviewDataGridView.Location = new Point(16, 46);
            inventoryOverviewDataGridView.Name = "inventoryOverviewDataGridView";
            inventoryOverviewDataGridView.ReadOnly = true;
            inventoryOverviewDataGridView.RowHeadersVisible = false;
            inventoryOverviewDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            inventoryOverviewDataGridView.Size = new Size(550, 479);
            inventoryOverviewDataGridView.TabIndex = 0;

            // inventoryOverviewTitleLabel
            inventoryOverviewTitleLabel.Dock = DockStyle.Top;
            inventoryOverviewTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            inventoryOverviewTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            inventoryOverviewTitleLabel.Location = new Point(16, 14);
            inventoryOverviewTitleLabel.Name = "inventoryOverviewTitleLabel";
            inventoryOverviewTitleLabel.Size = new Size(550, 32);
            inventoryOverviewTitleLabel.TabIndex = 1;
            inventoryOverviewTitleLabel.Text = "Inventory Overview";

            // statsTableLayoutPanel
            statsTableLayoutPanel.ColumnCount = 4;
            statsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsTableLayoutPanel.Controls.Add(totalProductsCard, 0, 0);
            statsTableLayoutPanel.Controls.Add(stockQuantityCard, 1, 0);
            statsTableLayoutPanel.Controls.Add(lowStockCard, 2, 0);
            statsTableLayoutPanel.Controls.Add(totalSalesCard, 3, 0);
            statsTableLayoutPanel.Dock = DockStyle.Top;
            statsTableLayoutPanel.Location = new Point(20, 20);
            statsTableLayoutPanel.Name = "statsTableLayoutPanel";
            statsTableLayoutPanel.RowCount = 1;
            statsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statsTableLayoutPanel.Size = new Size(1020, 115);
            statsTableLayoutPanel.TabIndex = 1;

            ConfigureStatCard(
                totalProductsCard, "totalProductsCard",
                totalProductsTitleLabel, "totalProductsTitleLabel", "Total Products", Color.FromArgb(148, 163, 184),
                totalProductsValueLabel, "totalProductsValueLabel", "0", Color.FromArgb(248, 250, 252),
                new Padding(0, 0, 8, 0));

            ConfigureStatCard(
                stockQuantityCard, "stockQuantityCard",
                stockQuantityTitleLabel, "stockQuantityTitleLabel", "Stock Quantity", Color.FromArgb(148, 163, 184),
                stockQuantityValueLabel, "stockQuantityValueLabel", "0", Color.FromArgb(248, 250, 252),
                new Padding(8, 0, 8, 0));

            ConfigureStatCard(
                lowStockCard, "lowStockCard",
                lowStockTitleLabel, "lowStockTitleLabel", "Low Stock", Color.FromArgb(148, 163, 184),
                lowStockValueLabel, "lowStockValueLabel", "0", Color.FromArgb(248, 113, 113),
                new Padding(8, 0, 8, 0));

            ConfigureStatCard(
                totalSalesCard, "totalSalesCard",
                totalSalesTitleLabel, "totalSalesTitleLabel", "Total Sales", Color.FromArgb(148, 163, 184),
                totalSalesValueLabel, "totalSalesValueLabel", "0.00", Color.FromArgb(52, 211, 153),
                new Padding(8, 0, 0, 0));

            // DashboardForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            ClientSize = new Size(1280, 760);
            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(sidebarPanel);
            MinimumSize = new Size(1024, 640);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stockify";

            sidebarPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            dashboardDetailsTableLayoutPanel.ResumeLayout(false);
            recentActivityPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)recentActivityDataGridView).EndInit();
            inventoryOverviewPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)inventoryOverviewDataGridView).EndInit();
            statsTableLayoutPanel.ResumeLayout(false);
            totalProductsCard.ResumeLayout(false);
            stockQuantityCard.ResumeLayout(false);
            lowStockCard.ResumeLayout(false);
            totalSalesCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void ConfigureNavButton(Guna2Button btn, string name, string text, int tabIndex)
        {
            btn.Animated = false;
            btn.BackColor = Color.Transparent;
            btn.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.DefaultButton;
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
            btn.FillColor = Color.Transparent;
            btn.Font = new Font("Segoe UI", 10F);
            btn.ForeColor = Color.FromArgb(148, 163, 184);
            btn.Height = 44;
            btn.MinimumSize = new Size(0, 44);
            btn.MaximumSize = new Size(0, 44);
            btn.ImageAlign = HorizontalAlignment.Left;
            btn.Name = name;
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.PressedColor = Color.Transparent;
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = HorizontalAlignment.Left;
        }

        private void ConfigureStatCard(
            Guna2Panel card, string cardName,
            Label titleLbl, string titleName, string titleText, Color titleColor,
            Label valLbl, string valName, string valText, Color valColor,
            Padding margin)
        {
            card.BorderColor = Color.FromArgb(51, 65, 85);
            card.BorderRadius = 14;
            card.BorderThickness = 1;
            card.Dock = DockStyle.Fill;
            card.FillColor = Color.FromArgb(18, 25, 39);
            card.Margin = margin;
            card.Name = cardName;
            card.Padding = new Padding(18, 14, 18, 14);

            titleLbl.Dock = DockStyle.Top;
            titleLbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            titleLbl.ForeColor = titleColor;
            titleLbl.Name = titleName;
            titleLbl.Height = 24;
            titleLbl.Text = titleText;

            valLbl.Dock = DockStyle.Fill;
            valLbl.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            valLbl.ForeColor = valColor;
            valLbl.Name = valName;
            valLbl.Text = valText;
            valLbl.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Clear();
            card.Controls.Add(valLbl);
            card.Controls.Add(titleLbl);
        }

        private Guna2Panel sidebarPanel = null!;
        private Label brandSubtitleLabel = null!;
        private Label brandTitleLabel = null!;
        private Guna2Button dashboardButton = null!;
        private Guna2Button productsButton = null!;
        private Guna2Button inventoryButton = null!;
        private Guna2Button salesButton = null!;
        private Guna2Button purchasesButton = null!;
        private Guna2Button reportsButton = null!;
        private Guna2Button dailyClosingsButton = null!;
        private Guna2Button settingsButton = null!;
        private Guna2Panel headerPanel = null!;
        private Label pageTitleLabel = null!;
        private Panel contentPanel = null!;
        private TableLayoutPanel statsTableLayoutPanel = null!;
        private Guna2Panel totalProductsCard = null!;
        private Label totalProductsValueLabel = null!;
        private Label totalProductsTitleLabel = null!;
        private Guna2Panel stockQuantityCard = null!;
        private Label stockQuantityValueLabel = null!;
        private Label stockQuantityTitleLabel = null!;
        private Guna2Panel lowStockCard = null!;
        private Label lowStockValueLabel = null!;
        private Label lowStockTitleLabel = null!;
        private Guna2Panel totalSalesCard = null!;
        private Label totalSalesValueLabel = null!;
        private Label totalSalesTitleLabel = null!;
        private TableLayoutPanel dashboardDetailsTableLayoutPanel = null!;
        private Guna2Panel recentActivityPanel = null!;
        private Label recentActivityTitleLabel = null!;
        private Guna2DataGridView recentActivityDataGridView = null!;
        private Guna2Panel inventoryOverviewPanel = null!;
        private Label inventoryOverviewTitleLabel = null!;
        private Guna2DataGridView inventoryOverviewDataGridView = null!;
    }
}