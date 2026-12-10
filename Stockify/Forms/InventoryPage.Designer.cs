using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class InventoryPage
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
            controlsPanel = new Panel();
            filterComboBox = new Guna2ComboBox();
            searchTextBox = new Guna2TextBox();
            adjustQtyTextBox = new Guna2TextBox();
            addStockButton = new Guna2Button();
            removeStockButton = new Guna2Button();
            titleLabel = new Label();
            spacerPanel = new Panel();
            gridCard = new Guna2Panel();
            inventoryGrid = new Guna2DataGridView();
            gridTitleLabel = new Label();

            topCard.SuspendLayout();
            controlsPanel.SuspendLayout();
            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inventoryGrid).BeginInit();
            SuspendLayout();

            // topCard
            topCard.BorderColor = Color.FromArgb(51, 65, 85);
            topCard.BorderRadius = 14;
            topCard.BorderThickness = 1;
            topCard.Controls.Add(controlsPanel);
            topCard.Controls.Add(titleLabel);
            topCard.Dock = DockStyle.Top;
            topCard.FillColor = Color.FromArgb(18, 25, 39);
            topCard.Location = new Point(0, 0);
            topCard.Name = "topCard";
            topCard.Padding = new Padding(22, 18, 22, 18);
            topCard.Size = new Size(1000, 130);
            topCard.TabIndex = 2;

            // controlsPanel
            controlsPanel.BackColor = Color.Transparent;
            controlsPanel.Controls.Add(filterComboBox);
            controlsPanel.Controls.Add(searchTextBox);
            controlsPanel.Controls.Add(adjustQtyTextBox);
            controlsPanel.Controls.Add(addStockButton);
            controlsPanel.Controls.Add(removeStockButton);
            controlsPanel.Dock = DockStyle.Bottom;
            controlsPanel.Location = new Point(22, 68);
            controlsPanel.Name = "controlsPanel";
            controlsPanel.Size = new Size(956, 44);
            controlsPanel.TabIndex = 0;

            // filterComboBox
            filterComboBox.BackColor = Color.Transparent;
            filterComboBox.BorderColor = Color.FromArgb(71, 85, 105);
            filterComboBox.BorderRadius = 8;
            filterComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            filterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            filterComboBox.FillColor = Color.FromArgb(30, 41, 59);
            filterComboBox.FocusedColor = Color.FromArgb(99, 102, 241);
            filterComboBox.FocusedState.BorderColor = Color.FromArgb(99, 102, 241);
            filterComboBox.Font = new Font("Segoe UI", 9.5F);
            filterComboBox.ForeColor = Color.White;
            filterComboBox.ItemHeight = 30;
            filterComboBox.Items.AddRange(new object[] { "All Stock", "Low Stock", "Out of Stock" });
            filterComboBox.Location = new Point(0, 4);
            filterComboBox.Name = "filterComboBox";
            filterComboBox.Size = new Size(160, 36);
            filterComboBox.TabIndex = 0;

            // searchTextBox
            searchTextBox.BorderColor = Color.FromArgb(71, 85, 105);
            searchTextBox.BorderRadius = 8;
            searchTextBox.FillColor = Color.FromArgb(30, 41, 59);
            searchTextBox.Font = new Font("Segoe UI", 9.5F);
            searchTextBox.ForeColor = Color.White;
            searchTextBox.Location = new Point(172, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search by name, SKU, or category...";
            searchTextBox.Size = new Size(280, 36);
            searchTextBox.TabIndex = 1;

            // adjustQtyTextBox
            adjustQtyTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            adjustQtyTextBox.BorderColor = Color.FromArgb(71, 85, 105);
            adjustQtyTextBox.BorderRadius = 8;
            adjustQtyTextBox.DefaultText = "1";
            adjustQtyTextBox.FillColor = Color.FromArgb(30, 41, 59);
            adjustQtyTextBox.Font = new Font("Segoe UI", 9.5F);
            adjustQtyTextBox.ForeColor = Color.White;
            adjustQtyTextBox.Location = new Point(620, 4);
            adjustQtyTextBox.Name = "adjustQtyTextBox";
            adjustQtyTextBox.PlaceholderText = "Qty";
            adjustQtyTextBox.Size = new Size(90, 36);
            adjustQtyTextBox.TabIndex = 2;

            // addStockButton
            addStockButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addStockButton.BorderRadius = 8;
            addStockButton.Cursor = Cursors.Hand;
            addStockButton.FillColor = Color.FromArgb(16, 185, 129);
            addStockButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            addStockButton.ForeColor = Color.White;
            addStockButton.Location = new Point(720, 4);
            addStockButton.Name = "addStockButton";
            addStockButton.Size = new Size(112, 36);
            addStockButton.TabIndex = 3;
            addStockButton.Text = "+ Add Stock";

            // removeStockButton
            removeStockButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            removeStockButton.BorderRadius = 8;
            removeStockButton.Cursor = Cursors.Hand;
            removeStockButton.FillColor = Color.FromArgb(239, 68, 68);
            removeStockButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            removeStockButton.ForeColor = Color.White;
            removeStockButton.Location = new Point(842, 4);
            removeStockButton.Name = "removeStockButton";
            removeStockButton.Size = new Size(114, 36);
            removeStockButton.TabIndex = 4;
            removeStockButton.Text = "- Remove";

            // titleLabel
            titleLabel.BackColor = Color.FromArgb(18, 25, 39);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            titleLabel.Location = new Point(22, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(956, 32);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Inventory & Stock Control";

            // spacerPanel
            spacerPanel.BackColor = Color.Transparent;
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Location = new Point(0, 130);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.Size = new Size(1000, 16);
            spacerPanel.TabIndex = 1;

            // gridCard
            gridCard.BorderColor = Color.FromArgb(51, 65, 85);
            gridCard.BorderRadius = 14;
            gridCard.BorderThickness = 1;
            gridCard.Controls.Add(inventoryGrid);
            gridCard.Controls.Add(gridTitleLabel);
            gridCard.Dock = DockStyle.Fill;
            gridCard.FillColor = Color.FromArgb(18, 25, 39);
            gridCard.Location = new Point(0, 146);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(22, 18, 22, 18);
            gridCard.Size = new Size(1000, 534);
            gridCard.TabIndex = 0;

            // inventoryGrid
            inventoryGrid.AllowUserToAddRows = false;
            inventoryGrid.AllowUserToDeleteRows = false;
            inventoryGrid.AllowUserToResizeRows = false;
            inventoryGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            inventoryGrid.BackgroundColor = Color.FromArgb(18, 25, 39);
            inventoryGrid.BorderStyle = BorderStyle.None;
            inventoryGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            inventoryGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            inventoryGrid.ColumnHeadersHeight = 38;
            inventoryGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            inventoryGrid.Dock = DockStyle.Fill;
            inventoryGrid.EnableHeadersVisualStyles = false;
            inventoryGrid.GridColor = Color.FromArgb(30, 41, 59);
            inventoryGrid.Location = new Point(22, 50);
            inventoryGrid.Name = "inventoryGrid";
            inventoryGrid.ReadOnly = true;
            inventoryGrid.RowHeadersVisible = false;
            inventoryGrid.RowTemplate.Height = 36;
            inventoryGrid.ScrollBars = ScrollBars.Vertical;
            inventoryGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            inventoryGrid.Size = new Size(956, 466);
            inventoryGrid.TabIndex = 0;

            // gridTitleLabel
            gridTitleLabel.BackColor = Color.FromArgb(18, 25, 39);
            gridTitleLabel.Dock = DockStyle.Top;
            gridTitleLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            gridTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            gridTitleLabel.Location = new Point(22, 18);
            gridTitleLabel.Name = "gridTitleLabel";
            gridTitleLabel.Size = new Size(956, 32);
            gridTitleLabel.TabIndex = 1;
            gridTitleLabel.Text = "Stock Levels";

            // InventoryPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(gridCard);
            Controls.Add(spacerPanel);
            Controls.Add(topCard);
            Name = "InventoryPage";
            Size = new Size(1000, 680);

            topCard.ResumeLayout(false);
            controlsPanel.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)inventoryGrid).EndInit();
            ResumeLayout(false);
        }

        private Guna2Panel topCard = null!;
        private Label titleLabel = null!;
        private Panel controlsPanel = null!;
        private Guna2ComboBox filterComboBox = null!;
        private Guna2TextBox searchTextBox = null!;
        private Guna2TextBox adjustQtyTextBox = null!;
        private Guna2Button addStockButton = null!;
        private Guna2Button removeStockButton = null!;
        private Panel spacerPanel = null!;
        private Guna2Panel gridCard = null!;
        private Label gridTitleLabel = null!;
        private Guna2DataGridView inventoryGrid = null!;
    }
}