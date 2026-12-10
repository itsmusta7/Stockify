using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class ReportsPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            statsLayout = new TableLayoutPanel();
            salesCard = new Guna2Panel();
            salesTitleLabel = new Label();
            salesValueLabel = new Label();
            purchasesCard = new Guna2Panel();
            purchasesTitleLabel = new Label();
            purchasesValueLabel = new Label();
            profitCard = new Guna2Panel();
            profitTitleLabel = new Label();
            profitValueLabel = new Label();
            inventoryCard = new Guna2Panel();
            inventoryTitleLabel = new Label();
            inventoryValueLabel = new Label();
            spacerPanel = new Panel();
            gridCard = new Guna2Panel();
            toolbarPanel = new Panel();
            reportTypeComboBox = new Guna2ComboBox();
            exportCsvButton = new Guna2Button();
            searchTextBox = new Guna2TextBox();
            reportsGrid = new Guna2DataGridView();

            statsLayout.SuspendLayout();
            salesCard.SuspendLayout();
            purchasesCard.SuspendLayout();
            profitCard.SuspendLayout();
            inventoryCard.SuspendLayout();
            gridCard.SuspendLayout();
            toolbarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportsGrid).BeginInit();
            SuspendLayout();

            // statsLayout
            statsLayout.BackColor = Color.Transparent;
            statsLayout.ColumnCount = 4;
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.Controls.Add(salesCard, 0, 0);
            statsLayout.Controls.Add(purchasesCard, 1, 0);
            statsLayout.Controls.Add(profitCard, 2, 0);
            statsLayout.Controls.Add(inventoryCard, 3, 0);
            statsLayout.Dock = DockStyle.Top;
            statsLayout.Location = new Point(0, 0);
            statsLayout.Name = "statsLayout";
            statsLayout.RowCount = 1;
            statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statsLayout.Size = new Size(1000, 115);

            ConfigureStatCard(salesCard, salesTitleLabel, salesValueLabel, "Total Sales", Color.FromArgb(52, 211, 153), new Padding(0, 0, 10, 0));
            ConfigureStatCard(purchasesCard, purchasesTitleLabel, purchasesValueLabel, "Total Purchases", Color.FromArgb(248, 113, 113), new Padding(5, 0, 5, 0));
            ConfigureStatCard(profitCard, profitTitleLabel, profitValueLabel, "Net (Sales - Purchases)", Color.FromArgb(99, 102, 241), new Padding(5, 0, 5, 0));
            ConfigureStatCard(inventoryCard, inventoryTitleLabel, inventoryValueLabel, "Inventory Value", Color.FromArgb(56, 189, 248), new Padding(10, 0, 0, 0));

            // spacerPanel
            spacerPanel.BackColor = Color.Transparent;
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Location = new Point(0, 115);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.Size = new Size(1000, 16);

            // gridCard
            gridCard.BorderColor = Color.FromArgb(51, 65, 85);
            gridCard.BorderRadius = 14;
            gridCard.BorderThickness = 1;
            gridCard.Controls.Add(reportsGrid);
            gridCard.Controls.Add(toolbarPanel);
            gridCard.Dock = DockStyle.Fill;
            gridCard.FillColor = Color.FromArgb(18, 25, 39);
            gridCard.Location = new Point(0, 131);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(22, 18, 22, 18);
            gridCard.Size = new Size(1000, 549);

            // toolbarPanel
            toolbarPanel.BackColor = Color.Transparent;
            toolbarPanel.Controls.Add(reportTypeComboBox);
            toolbarPanel.Controls.Add(exportCsvButton);
            toolbarPanel.Controls.Add(searchTextBox);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Location = new Point(22, 18);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Size = new Size(956, 48);

            // reportTypeComboBox
            reportTypeComboBox.BackColor = Color.Transparent;
            reportTypeComboBox.BorderColor = Color.FromArgb(51, 65, 85);
            reportTypeComboBox.BorderRadius = 8;
            reportTypeComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            reportTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            reportTypeComboBox.FillColor = Color.FromArgb(30, 41, 59);
            reportTypeComboBox.FocusedColor = Color.FromArgb(99, 102, 241);
            reportTypeComboBox.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            reportTypeComboBox.ForeColor = Color.White;
            reportTypeComboBox.ItemHeight = 30;
            reportTypeComboBox.Items.AddRange(new object[] { "Sales Report", "Purchases Report", "Low Stock Report" });
            reportTypeComboBox.Location = new Point(0, 4);
            reportTypeComboBox.Name = "reportTypeComboBox";
            reportTypeComboBox.Size = new Size(210, 36);

            // exportCsvButton
            exportCsvButton.BorderRadius = 8;
            exportCsvButton.Cursor = Cursors.Hand;
            exportCsvButton.FillColor = Color.FromArgb(99, 102, 241);
            exportCsvButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            exportCsvButton.ForeColor = Color.White;
            exportCsvButton.Location = new Point(222, 4);
            exportCsvButton.Name = "exportCsvButton";
            exportCsvButton.Size = new Size(140, 36);
            exportCsvButton.Text = "Export CSV";

            // searchTextBox
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchTextBox.BorderColor = Color.FromArgb(71, 85, 105);
            searchTextBox.BorderRadius = 8;
            searchTextBox.FillColor = Color.FromArgb(30, 41, 59);
            searchTextBox.Font = new Font("Segoe UI", 9.5F);
            searchTextBox.ForeColor = Color.White;
            searchTextBox.Location = new Point(656, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Filter report...";
            searchTextBox.Size = new Size(300, 36);

            // reportsGrid
            reportsGrid.AllowUserToAddRows = false;
            reportsGrid.AllowUserToDeleteRows = false;
            reportsGrid.AllowUserToResizeRows = false;
            reportsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportsGrid.BackgroundColor = Color.FromArgb(18, 25, 39);
            reportsGrid.BorderStyle = BorderStyle.None;
            reportsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            reportsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            reportsGrid.ColumnHeadersHeight = 38;
            reportsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            reportsGrid.Dock = DockStyle.Fill;
            reportsGrid.EnableHeadersVisualStyles = false;
            reportsGrid.GridColor = Color.FromArgb(30, 41, 59);
            reportsGrid.Location = new Point(22, 66);
            reportsGrid.Name = "reportsGrid";
            reportsGrid.ReadOnly = true;
            reportsGrid.RowHeadersVisible = false;
            reportsGrid.RowTemplate.Height = 36;
            reportsGrid.ScrollBars = ScrollBars.Vertical;
            reportsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reportsGrid.Size = new Size(956, 465);

            // ReportsPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(gridCard);
            Controls.Add(spacerPanel);
            Controls.Add(statsLayout);
            Name = "ReportsPage";
            Size = new Size(1000, 680);

            statsLayout.ResumeLayout(false);
            salesCard.ResumeLayout(false);
            purchasesCard.ResumeLayout(false);
            profitCard.ResumeLayout(false);
            inventoryCard.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            toolbarPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reportsGrid).EndInit();
            ResumeLayout(false);
        }

        private void ConfigureStatCard(Guna2Panel card, Label titleLbl, Label valueLbl, string title, Color borderColor, Padding margin)
        {
            card.BorderColor = borderColor;
            card.BorderRadius = 14;
            card.BorderThickness = 1;
            card.Dock = DockStyle.Fill;
            card.FillColor = Color.FromArgb(18, 25, 39);
            card.Margin = margin;
            card.Padding = new Padding(18, 14, 18, 14);

            titleLbl.Dock = DockStyle.Top;
            titleLbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            titleLbl.ForeColor = Color.FromArgb(148, 163, 184);
            titleLbl.Height = 24;
            titleLbl.Text = title;

            valueLbl.Dock = DockStyle.Fill;
            valueLbl.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            valueLbl.ForeColor = borderColor;
            valueLbl.Text = "0";
            valueLbl.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(valueLbl);
            card.Controls.Add(titleLbl);
        }

        private TableLayoutPanel statsLayout;
        private Guna2Panel salesCard;
        private Label salesTitleLabel;
        private Label salesValueLabel;
        private Guna2Panel purchasesCard;
        private Label purchasesTitleLabel;
        private Label purchasesValueLabel;
        private Guna2Panel profitCard;
        private Label profitTitleLabel;
        private Label profitValueLabel;
        private Guna2Panel inventoryCard;
        private Label inventoryTitleLabel;
        private Label inventoryValueLabel;
        private Panel spacerPanel;
        private Guna2Panel gridCard;
        private Panel toolbarPanel;
        private Guna2ComboBox reportTypeComboBox;
        private Guna2Button exportCsvButton;
        private Guna2TextBox searchTextBox;
        private Guna2DataGridView reportsGrid;
    }
}