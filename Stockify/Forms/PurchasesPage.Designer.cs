using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class PurchasesPage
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
            recordPurchaseButton = new Guna2Button();
            cancelPurchaseButton = new Guna2Button();
            searchTextBox = new Guna2TextBox();
            fieldsLayout = new TableLayoutPanel();
            productLabel = new Label();
            qtyLabel = new Label();
            costLabel = new Label();
            totalLabel = new Label();
            productComboBox = new Guna2ComboBox();
            qtyTextBox = new Guna2TextBox();
            costTextBox = new Guna2TextBox();
            totalValueLabel = new Label();
            titleLabel = new Label();
            spacerPanel = new Panel();
            gridCard = new Guna2Panel();
            purchasesGrid = new Guna2DataGridView();
            gridTitleLabel = new Label();

            topCard.SuspendLayout();
            actionsPanel.SuspendLayout();
            fieldsLayout.SuspendLayout();
            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)purchasesGrid).BeginInit();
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
            actionsPanel.Controls.Add(recordPurchaseButton);
            actionsPanel.Controls.Add(cancelPurchaseButton);
            actionsPanel.Controls.Add(searchTextBox);
            actionsPanel.Dock = DockStyle.Bottom;
            actionsPanel.Location = new Point(22, 128);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Size = new Size(956, 44);
            actionsPanel.TabIndex = 0;

            // recordPurchaseButton
            recordPurchaseButton.BorderRadius = 8;
            recordPurchaseButton.Cursor = Cursors.Hand;
            recordPurchaseButton.FillColor = Color.FromArgb(16, 185, 129);
            recordPurchaseButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            recordPurchaseButton.ForeColor = Color.White;
            recordPurchaseButton.Location = new Point(0, 4);
            recordPurchaseButton.Name = "recordPurchaseButton";
            recordPurchaseButton.Size = new Size(165, 36);
            recordPurchaseButton.TabIndex = 0;
            recordPurchaseButton.Text = "+ Add Purchase";

            // cancelPurchaseButton
            cancelPurchaseButton.BorderRadius = 8;
            cancelPurchaseButton.Cursor = Cursors.Hand;
            cancelPurchaseButton.FillColor = Color.FromArgb(239, 68, 68);
            cancelPurchaseButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cancelPurchaseButton.ForeColor = Color.White;
            cancelPurchaseButton.Location = new Point(177, 4);
            cancelPurchaseButton.Name = "cancelPurchaseButton";
            cancelPurchaseButton.Size = new Size(145, 36);
            cancelPurchaseButton.TabIndex = 1;
            cancelPurchaseButton.Text = "Cancel Purchase";

            // searchTextBox
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchTextBox.BorderColor = Color.FromArgb(71, 85, 105);
            searchTextBox.BorderRadius = 8;
            searchTextBox.FillColor = Color.FromArgb(30, 41, 59);
            searchTextBox.Font = new Font("Segoe UI", 9.5F);
            searchTextBox.ForeColor = Color.White;
            searchTextBox.Location = new Point(656, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search purchases by product or SKU...";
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
            fieldsLayout.Controls.Add(costLabel, 2, 0);
            fieldsLayout.Controls.Add(totalLabel, 3, 0);
            fieldsLayout.Controls.Add(productComboBox, 0, 1);
            fieldsLayout.Controls.Add(qtyTextBox, 1, 1);
            fieldsLayout.Controls.Add(costTextBox, 2, 1);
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
            ConfigureLabel(costLabel, "costLabel", "Unit Cost");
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

            // costTextBox
            costTextBox.BorderColor = Color.FromArgb(51, 65, 85);
            costTextBox.BorderRadius = 8;
            costTextBox.Dock = DockStyle.Fill;
            costTextBox.FillColor = Color.FromArgb(30, 41, 59);
            costTextBox.Font = new Font("Segoe UI", 9.5F);
            costTextBox.ForeColor = Color.White;
            costTextBox.Location = new Point(572, 24);
            costTextBox.Margin = new Padding(0, 2, 10, 2);
            costTextBox.Name = "costTextBox";
            costTextBox.PlaceholderText = "0.00";
            costTextBox.Size = new Size(181, 38);
            costTextBox.TabIndex = 6;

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
            titleLabel.Text = "New Purchase";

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
            gridCard.Controls.Add(purchasesGrid);
            gridCard.Controls.Add(gridTitleLabel);
            gridCard.Dock = DockStyle.Fill;
            gridCard.FillColor = Color.FromArgb(18, 25, 39);
            gridCard.Location = new Point(0, 206);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(22, 18, 22, 18);
            gridCard.Size = new Size(1000, 474);
            gridCard.TabIndex = 0;

            // purchasesGrid
            purchasesGrid.AllowUserToAddRows = false;
            purchasesGrid.AllowUserToDeleteRows = false;
            purchasesGrid.AllowUserToResizeRows = false;
            purchasesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            purchasesGrid.BackgroundColor = Color.FromArgb(18, 25, 39);
            purchasesGrid.BorderStyle = BorderStyle.None;
            purchasesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            purchasesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            purchasesGrid.ColumnHeadersHeight = 38;
            purchasesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            purchasesGrid.Dock = DockStyle.Fill;
            purchasesGrid.EnableHeadersVisualStyles = false;
            purchasesGrid.GridColor = Color.FromArgb(30, 41, 59);
            purchasesGrid.Location = new Point(22, 50);
            purchasesGrid.Name = "purchasesGrid";
            purchasesGrid.ReadOnly = true;
            purchasesGrid.RowHeadersVisible = false;
            purchasesGrid.RowTemplate.Height = 36;
            purchasesGrid.ScrollBars = ScrollBars.Vertical;
            purchasesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            purchasesGrid.Size = new Size(956, 406);
            purchasesGrid.TabIndex = 0;

            // gridTitleLabel
            gridTitleLabel.BackColor = Color.FromArgb(18, 25, 39);
            gridTitleLabel.Dock = DockStyle.Top;
            gridTitleLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            gridTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            gridTitleLabel.Location = new Point(22, 18);
            gridTitleLabel.Name = "gridTitleLabel";
            gridTitleLabel.Size = new Size(956, 32);
            gridTitleLabel.TabIndex = 1;
            gridTitleLabel.Text = "Purchases History";

            // PurchasesPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(gridCard);
            Controls.Add(spacerPanel);
            Controls.Add(topCard);
            Name = "PurchasesPage";
            Size = new Size(1000, 680);

            topCard.ResumeLayout(false);
            actionsPanel.ResumeLayout(false);
            fieldsLayout.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)purchasesGrid).EndInit();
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
        private Label costLabel = null!;
        private Label totalLabel = null!;
        private Guna2ComboBox productComboBox = null!;
        private Guna2TextBox qtyTextBox = null!;
        private Guna2TextBox costTextBox = null!;
        private Label totalValueLabel = null!;
        private Panel actionsPanel = null!;
        private Guna2Button recordPurchaseButton = null!;
        private Guna2Button cancelPurchaseButton = null!;
        private Guna2TextBox searchTextBox = null!;
        private Panel spacerPanel = null!;
        private Guna2Panel gridCard = null!;
        private Label gridTitleLabel = null!;
        private Guna2DataGridView purchasesGrid = null!;
    }
}