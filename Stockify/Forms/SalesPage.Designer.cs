using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class SalesPage
    {
        private System.ComponentModel.IContainer? components = null;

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
            topCard = new Guna2Panel();
            actionsPanel = new Panel();
            completeSaleButton = new Guna2Button();
            cancelSaleButton = new Guna2Button();
            searchTextBox = new Guna2TextBox();
            fieldsLayout = new TableLayoutPanel();
            productLabel = new Label();
            qtyLabel = new Label();
            priceLabel = new Label();
            totalLabel = new Label();
            productComboBox = new Guna2ComboBox();
            qtyTextBox = new Guna2TextBox();
            priceTextBox = new Guna2TextBox();
            totalValueLabel = new Label();
            titleLabel = new Label();
            spacerPanel = new Panel();
            gridCard = new Guna2Panel();
            salesGrid = new Guna2DataGridView();
            gridTitleLabel = new Label();

            topCard.SuspendLayout();
            actionsPanel.SuspendLayout();
            fieldsLayout.SuspendLayout();
            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)salesGrid).BeginInit();
            SuspendLayout();

            // topCard
            topCard.BorderColor = Color.FromArgb(51, 65, 85);
            topCard.BorderRadius = 14;
            topCard.BorderThickness = 1;
            topCard.Controls.Add(actionsPanel);
            topCard.Controls.Add(fieldsLayout);
            topCard.Controls.Add(titleLabel);
            topCard.Dock = DockStyle.Top;
            topCard.FillColor = Color.FromArgb(18, 25, 39);
            topCard.Location = new Point(0, 0);
            topCard.Name = "topCard";
            topCard.Padding = new Padding(22, 18, 22, 18);
            topCard.Size = new Size(1000, 190);
            topCard.TabIndex = 2;

            // actionsPanel
            actionsPanel.BackColor = Color.Transparent;
            actionsPanel.Controls.Add(completeSaleButton);
            actionsPanel.Controls.Add(cancelSaleButton);
            actionsPanel.Controls.Add(searchTextBox);
            actionsPanel.Dock = DockStyle.Bottom;
            actionsPanel.Location = new Point(22, 128);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Size = new Size(956, 44);
            actionsPanel.TabIndex = 0;

            // completeSaleButton
            completeSaleButton.BorderRadius = 8;
            completeSaleButton.Cursor = Cursors.Hand;
            completeSaleButton.FillColor = Color.FromArgb(99, 102, 241);
            completeSaleButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            completeSaleButton.ForeColor = Color.White;
            completeSaleButton.Location = new Point(0, 4);
            completeSaleButton.Name = "completeSaleButton";
            completeSaleButton.Size = new Size(150, 36);
            completeSaleButton.TabIndex = 0;
            completeSaleButton.Text = "Complete Sale";

            // cancelSaleButton
            cancelSaleButton.BorderRadius = 8;
            cancelSaleButton.Cursor = Cursors.Hand;
            cancelSaleButton.FillColor = Color.FromArgb(239, 68, 68);
            cancelSaleButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cancelSaleButton.ForeColor = Color.White;
            cancelSaleButton.Location = new Point(162, 4);
            cancelSaleButton.Name = "cancelSaleButton";
            cancelSaleButton.Size = new Size(130, 36);
            cancelSaleButton.TabIndex = 1;
            cancelSaleButton.Text = "Cancel Sale";

            // searchTextBox
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchTextBox.BorderColor = Color.FromArgb(71, 85, 105);
            searchTextBox.BorderRadius = 8;
            searchTextBox.FillColor = Color.FromArgb(30, 41, 59);
            searchTextBox.Font = new Font("Segoe UI", 9.5F);
            searchTextBox.ForeColor = Color.White;
            searchTextBox.Location = new Point(656, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search sales by product or SKU...";
            searchTextBox.Size = new Size(300, 36);
            searchTextBox.TabIndex = 2;

            // fieldsLayout
            fieldsLayout.BackColor = Color.Transparent;
            fieldsLayout.ColumnCount = 4;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            fieldsLayout.Controls.Add(productLabel, 0, 0);
            fieldsLayout.Controls.Add(qtyLabel, 1, 0);
            fieldsLayout.Controls.Add(priceLabel, 2, 0);
            fieldsLayout.Controls.Add(totalLabel, 3, 0);
            fieldsLayout.Controls.Add(productComboBox, 0, 1);
            fieldsLayout.Controls.Add(qtyTextBox, 1, 1);
            fieldsLayout.Controls.Add(priceTextBox, 2, 1);
            fieldsLayout.Controls.Add(totalValueLabel, 3, 1);
            fieldsLayout.Dock = DockStyle.Top;
            fieldsLayout.Location = new Point(22, 50);
            fieldsLayout.Name = "fieldsLayout";
            fieldsLayout.RowCount = 2;
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            fieldsLayout.Size = new Size(956, 64);
            fieldsLayout.TabIndex = 1;

            ConfigureLabel(productLabel, "productLabel", "Product");
            ConfigureLabel(qtyLabel, "qtyLabel", "Quantity");
            ConfigureLabel(priceLabel, "priceLabel", "Unit Price");
            ConfigureLabel(totalLabel, "totalLabel", "Total");

            // productComboBox
            productComboBox.BackColor = Color.Transparent;
            productComboBox.BorderColor = Color.FromArgb(51, 65, 85);
            productComboBox.BorderRadius = 8;
            productComboBox.Dock = DockStyle.Fill;
            productComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            productComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            productComboBox.FillColor = Color.FromArgb(30, 41, 59);
            productComboBox.FocusedColor = Color.FromArgb(99, 102, 241);
            productComboBox.FocusedState.BorderColor = Color.FromArgb(99, 102, 241);
            productComboBox.Font = new Font("Segoe UI", 9.5F);
            productComboBox.ForeColor = Color.White;
            productComboBox.ItemHeight = 30;
            productComboBox.Location = new Point(0, 24);
            productComboBox.Margin = new Padding(0, 2, 10, 2);
            productComboBox.Name = "productComboBox";
            productComboBox.Size = new Size(410, 36);
            productComboBox.TabIndex = 4;

            // qtyTextBox
            qtyTextBox.BorderColor = Color.FromArgb(51, 65, 85);
            qtyTextBox.BorderRadius = 8;
            qtyTextBox.DefaultText = "1";
            qtyTextBox.Dock = DockStyle.Fill;
            qtyTextBox.FillColor = Color.FromArgb(30, 41, 59);
            qtyTextBox.Font = new Font("Segoe UI", 9.5F);
            qtyTextBox.ForeColor = Color.White;
            qtyTextBox.Location = new Point(420, 24);
            qtyTextBox.Margin = new Padding(0, 2, 10, 2);
            qtyTextBox.Name = "qtyTextBox";
            qtyTextBox.PlaceholderText = "1";
            qtyTextBox.Size = new Size(142, 38);
            qtyTextBox.TabIndex = 5;

            // priceTextBox
            priceTextBox.BorderColor = Color.FromArgb(51, 65, 85);
            priceTextBox.BorderRadius = 8;
            priceTextBox.Dock = DockStyle.Fill;
            priceTextBox.FillColor = Color.FromArgb(30, 41, 59);
            priceTextBox.Font = new Font("Segoe UI", 9.5F);
            priceTextBox.ForeColor = Color.White;
            priceTextBox.Location = new Point(572, 24);
            priceTextBox.Margin = new Padding(0, 2, 10, 2);
            priceTextBox.Name = "priceTextBox";
            priceTextBox.PlaceholderText = "0.00";
            priceTextBox.Size = new Size(181, 38);
            priceTextBox.TabIndex = 6;

            // totalValueLabel
            totalValueLabel.Dock = DockStyle.Fill;
            totalValueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            totalValueLabel.ForeColor = Color.FromArgb(52, 211, 153);
            totalValueLabel.Location = new Point(766, 22);
            totalValueLabel.Name = "totalValueLabel";
            totalValueLabel.Size = new Size(187, 42);
            totalValueLabel.TabIndex = 7;
            totalValueLabel.Text = "0.00";
            totalValueLabel.TextAlign = ContentAlignment.MiddleLeft;

            // titleLabel
            titleLabel.BackColor = Color.FromArgb(18, 25, 39);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            titleLabel.Location = new Point(22, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(956, 32);
            titleLabel.TabIndex = 2;
            titleLabel.Text = "New Sale";

            // spacerPanel
            spacerPanel.BackColor = Color.Transparent;
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Location = new Point(0, 190);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.Size = new Size(1000, 16);
            spacerPanel.TabIndex = 1;

            // gridCard
            gridCard.BorderColor = Color.FromArgb(51, 65, 85);
            gridCard.BorderRadius = 14;
            gridCard.BorderThickness = 1;
            gridCard.Controls.Add(salesGrid);
            gridCard.Controls.Add(gridTitleLabel);
            gridCard.Dock = DockStyle.Fill;
            gridCard.FillColor = Color.FromArgb(18, 25, 39);
            gridCard.Location = new Point(0, 206);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(22, 18, 22, 18);
            gridCard.Size = new Size(1000, 474);
            gridCard.TabIndex = 0;

            // salesGrid
            salesGrid.AllowUserToAddRows = false;
            salesGrid.AllowUserToDeleteRows = false;
            salesGrid.AllowUserToResizeRows = false;
            salesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            salesGrid.BackgroundColor = Color.FromArgb(18, 25, 39);
            salesGrid.BorderStyle = BorderStyle.None;
            salesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            salesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            salesGrid.ColumnHeadersHeight = 38;
            salesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            salesGrid.Dock = DockStyle.Fill;
            salesGrid.EnableHeadersVisualStyles = false;
            salesGrid.GridColor = Color.FromArgb(30, 41, 59);
            salesGrid.Location = new Point(22, 50);
            salesGrid.Name = "salesGrid";
            salesGrid.ReadOnly = true;
            salesGrid.RowHeadersVisible = false;
            salesGrid.RowTemplate.Height = 36;
            salesGrid.ScrollBars = ScrollBars.Vertical;
            salesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            salesGrid.Size = new Size(956, 406);
            salesGrid.TabIndex = 0;

            // gridTitleLabel
            gridTitleLabel.BackColor = Color.FromArgb(18, 25, 39);
            gridTitleLabel.Dock = DockStyle.Top;
            gridTitleLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            gridTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            gridTitleLabel.Location = new Point(22, 18);
            gridTitleLabel.Name = "gridTitleLabel";
            gridTitleLabel.Size = new Size(956, 32);
            gridTitleLabel.TabIndex = 1;
            gridTitleLabel.Text = "Sales History";

            // SalesPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(gridCard);
            Controls.Add(spacerPanel);
            Controls.Add(topCard);
            Name = "SalesPage";
            Size = new Size(1000, 680);

            topCard.ResumeLayout(false);
            actionsPanel.ResumeLayout(false);
            fieldsLayout.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)salesGrid).EndInit();
            ResumeLayout(false);
        }

        private void ConfigureLabel(Label lbl, string name, string text)
        {
            lbl.Name = name;
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(148, 163, 184);
            lbl.Margin = new Padding(0, 0, 10, 2);
            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.BottomLeft;
        }

        private Guna2Panel topCard = null!;
        private Label titleLabel = null!;
        private TableLayoutPanel fieldsLayout = null!;
        private Label productLabel = null!;
        private Label qtyLabel = null!;
        private Label priceLabel = null!;
        private Label totalLabel = null!;
        private Guna2ComboBox productComboBox = null!;
        private Guna2TextBox qtyTextBox = null!;
        private Guna2TextBox priceTextBox = null!;
        private Label totalValueLabel = null!;
        private Panel actionsPanel = null!;
        private Guna2Button completeSaleButton = null!;
        private Guna2Button cancelSaleButton = null!;
        private Guna2TextBox searchTextBox = null!;
        private Panel spacerPanel = null!;
        private Guna2Panel gridCard = null!;
        private Label gridTitleLabel = null!;
        private Guna2DataGridView salesGrid = null!;
    }
}