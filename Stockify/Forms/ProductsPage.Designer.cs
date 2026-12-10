using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class ProductsPage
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges25 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges26 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges27 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges28 = new Guna.UI2.WinForms.Suite.CustomizableEdges();

            gridCard = new Guna2Panel();
            productsGrid = new Guna2DataGridView();
            gridTitleLabel = new Label();
            spacerPanel = new Panel();
            editorCard = new Guna2Panel();
            actionsPanel = new Panel();
            addButton = new Guna2Button();
            updateButton = new Guna2Button();
            deleteButton = new Guna2Button();
            clearButton = new Guna2Button();
            searchTextBox = new Guna2TextBox();
            fieldsLayout = new TableLayoutPanel();
            nameLabel = new Label();
            skuLabel = new Label();
            categoryLabel = new Label();
            buyPriceLabel = new Label();
            sellPriceLabel = new Label();
            qtyLabel = new Label();
            minStockLabel = new Label();
            nameTextBox = new Guna2TextBox();
            skuTextBox = new Guna2TextBox();
            categoryTextBox = new Guna2TextBox();
            buyPriceTextBox = new Guna2TextBox();
            sellPriceTextBox = new Guna2TextBox();
            qtyTextBox = new Guna2TextBox();
            minStockTextBox = new Guna2TextBox();
            editorTitleLabel = new Label();

            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productsGrid).BeginInit();
            editorCard.SuspendLayout();
            actionsPanel.SuspendLayout();
            fieldsLayout.SuspendLayout();
            SuspendLayout();

            // gridCard
            gridCard.BorderColor = Color.FromArgb(51, 65, 85);
            gridCard.BorderRadius = 14;
            gridCard.BorderThickness = 1;
            gridCard.Controls.Add(productsGrid);
            gridCard.Controls.Add(gridTitleLabel);
            gridCard.CustomizableEdges = customizableEdges1;
            gridCard.Dock = DockStyle.Fill;
            gridCard.FillColor = Color.FromArgb(18, 25, 39);
            gridCard.Location = new Point(0, 231);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(22, 18, 22, 18);
            gridCard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            gridCard.Size = new Size(1000, 449);
            gridCard.TabIndex = 0;

            // productsGrid
            productsGrid.AllowUserToAddRows = false;
            productsGrid.AllowUserToDeleteRows = false;
            productsGrid.AllowUserToResizeRows = false;
            productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            productsGrid.BackgroundColor = Color.FromArgb(18, 25, 39);
            productsGrid.BorderStyle = BorderStyle.None;
            productsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            productsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            productsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            productsGrid.ColumnHeadersHeight = 38;
            productsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 25, 39);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(79, 70, 229);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            productsGrid.DefaultCellStyle = dataGridViewCellStyle2;
            productsGrid.Dock = DockStyle.Fill;
            productsGrid.EnableHeadersVisualStyles = false;
            productsGrid.GridColor = Color.FromArgb(30, 41, 59);
            productsGrid.Location = new Point(22, 50);
            productsGrid.Name = "productsGrid";
            productsGrid.ReadOnly = true;
            productsGrid.RowHeadersVisible = false;
            productsGrid.RowTemplate.Height = 36;
            productsGrid.ScrollBars = ScrollBars.Vertical;
            productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productsGrid.Size = new Size(956, 381);
            productsGrid.TabIndex = 0;

            // gridTitleLabel
            gridTitleLabel.BackColor = Color.FromArgb(18, 25, 39);
            gridTitleLabel.Dock = DockStyle.Top;
            gridTitleLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            gridTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            gridTitleLabel.Location = new Point(22, 18);
            gridTitleLabel.Name = "gridTitleLabel";
            gridTitleLabel.Size = new Size(956, 32);
            gridTitleLabel.TabIndex = 1;
            gridTitleLabel.Text = "Stored Products";

            // spacerPanel
            spacerPanel.BackColor = Color.Transparent;
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Location = new Point(0, 215);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.Size = new Size(1000, 16);
            spacerPanel.TabIndex = 1;

            // editorCard
            editorCard.BorderColor = Color.FromArgb(51, 65, 85);
            editorCard.BorderRadius = 14;
            editorCard.BorderThickness = 1;
            editorCard.Controls.Add(actionsPanel);
            editorCard.Controls.Add(fieldsLayout);
            editorCard.Controls.Add(editorTitleLabel);
            editorCard.CustomizableEdges = customizableEdges27;
            editorCard.Dock = DockStyle.Top;
            editorCard.FillColor = Color.FromArgb(18, 25, 39);
            editorCard.Location = new Point(0, 0);
            editorCard.Name = "editorCard";
            editorCard.Padding = new Padding(22, 18, 22, 18);
            editorCard.ShadowDecoration.CustomizableEdges = customizableEdges28;
            editorCard.Size = new Size(1000, 215);
            editorCard.TabIndex = 2;

            // actionsPanel
            actionsPanel.BackColor = Color.Transparent;
            actionsPanel.Controls.Add(addButton);
            actionsPanel.Controls.Add(updateButton);
            actionsPanel.Controls.Add(deleteButton);
            actionsPanel.Controls.Add(clearButton);
            actionsPanel.Controls.Add(searchTextBox);
            actionsPanel.Dock = DockStyle.Bottom;
            actionsPanel.Location = new Point(22, 153);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Size = new Size(956, 44);
            actionsPanel.TabIndex = 0;

            // addButton
            addButton.BorderRadius = 8;
            addButton.Cursor = Cursors.Hand;
            addButton.CustomizableEdges = customizableEdges3;
            addButton.FillColor = Color.FromArgb(99, 102, 241);
            addButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            addButton.ForeColor = Color.White;
            addButton.Location = new Point(0, 4);
            addButton.Name = "addButton";
            addButton.ShadowDecoration.CustomizableEdges = customizableEdges4;
            addButton.Size = new Size(100, 34);
            addButton.TabIndex = 0;
            addButton.Text = "+ Add";

            // updateButton
            updateButton.BorderRadius = 8;
            updateButton.Cursor = Cursors.Hand;
            updateButton.CustomizableEdges = customizableEdges5;
            updateButton.FillColor = Color.FromArgb(16, 185, 129);
            updateButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            updateButton.ForeColor = Color.White;
            updateButton.Location = new Point(114, 4);
            updateButton.Name = "updateButton";
            updateButton.ShadowDecoration.CustomizableEdges = customizableEdges6;
            updateButton.Size = new Size(100, 34);
            updateButton.TabIndex = 1;
            updateButton.Text = "Update";




            // deleteButton
            deleteButton.BorderRadius = 8;
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.CustomizableEdges = customizableEdges7;
            deleteButton.FillColor = Color.FromArgb(239, 68, 68);
            deleteButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            deleteButton.ForeColor = Color.White;
            deleteButton.Location = new Point(228, 4);
            deleteButton.Name = "deleteButton";
            deleteButton.ShadowDecoration.CustomizableEdges = customizableEdges8;
            deleteButton.Size = new Size(100, 34);
            deleteButton.TabIndex = 2;
            deleteButton.Text = "Delete";

            // clearButton
            clearButton.BorderRadius = 8;
            clearButton.Cursor = Cursors.Hand;
            clearButton.CustomizableEdges = customizableEdges9;
            clearButton.FillColor = Color.FromArgb(51, 65, 85);
            clearButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            clearButton.ForeColor = Color.White;
            clearButton.Location = new Point(342, 4);
            clearButton.Name = "clearButton";
            clearButton.ShadowDecoration.CustomizableEdges = customizableEdges10;
            clearButton.Size = new Size(100, 34);
            clearButton.TabIndex = 3;
            clearButton.Text = "Clear";

            // searchTextBox
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchTextBox.BorderColor = Color.FromArgb(71, 85, 105);
            searchTextBox.BorderRadius = 8;
            searchTextBox.CustomizableEdges = customizableEdges11;
            searchTextBox.DefaultText = "";
            searchTextBox.FillColor = Color.FromArgb(30, 41, 59);
            searchTextBox.Font = new Font("Segoe UI", 9.5F);
            searchTextBox.ForeColor = Color.White;
            searchTextBox.Location = new Point(656, 3);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search by name, SKU, or category...";
            searchTextBox.SelectedText = "";
            searchTextBox.ShadowDecoration.CustomizableEdges = customizableEdges12;
            searchTextBox.Size = new Size(300, 36);
            searchTextBox.TabIndex = 4;

            // fieldsLayout
            fieldsLayout.BackColor = Color.Transparent;
            fieldsLayout.ColumnCount = 7;
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5F));
            fieldsLayout.Controls.Add(nameLabel, 0, 0);
            fieldsLayout.Controls.Add(skuLabel, 1, 0);
            fieldsLayout.Controls.Add(categoryLabel, 2, 0);
            fieldsLayout.Controls.Add(buyPriceLabel, 3, 0);
            fieldsLayout.Controls.Add(sellPriceLabel, 4, 0);
            fieldsLayout.Controls.Add(qtyLabel, 5, 0);
            fieldsLayout.Controls.Add(minStockLabel, 6, 0);
            fieldsLayout.Controls.Add(nameTextBox, 0, 1);
            fieldsLayout.Controls.Add(skuTextBox, 1, 1);
            fieldsLayout.Controls.Add(categoryTextBox, 2, 1);
            fieldsLayout.Controls.Add(buyPriceTextBox, 3, 1);
            fieldsLayout.Controls.Add(sellPriceTextBox, 4, 1);
            fieldsLayout.Controls.Add(qtyTextBox, 5, 1);
            fieldsLayout.Controls.Add(minStockTextBox, 6, 1);
            fieldsLayout.Dock = DockStyle.Top;
            fieldsLayout.Location = new Point(22, 50);
            fieldsLayout.Margin = new Padding(0, 6, 0, 8);
            fieldsLayout.Name = "fieldsLayout";
            fieldsLayout.RowCount = 2;
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            fieldsLayout.Size = new Size(956, 68);
            fieldsLayout.TabIndex = 1;

            // Labels
            ConfigureFieldLabel(nameLabel, "nameLabel", "Product Name", 0);
            ConfigureFieldLabel(skuLabel, "skuLabel", "SKU", 1);
            ConfigureFieldLabel(categoryLabel, "categoryLabel", "Category", 2);
            ConfigureFieldLabel(buyPriceLabel, "buyPriceLabel", "Buy Price", 3);
            ConfigureFieldLabel(sellPriceLabel, "sellPriceLabel", "Sale Price", 4);
            ConfigureFieldLabel(qtyLabel, "qtyLabel", "Quantity", 5);
            ConfigureFieldLabel(minStockLabel, "minStockLabel", "Min Stock", 6);

            // TextBoxes
            ConfigureFieldBox(nameTextBox, customizableEdges13, customizableEdges14, "nameTextBox", "Product Name", 7);
            ConfigureFieldBox(skuTextBox, customizableEdges15, customizableEdges16, "skuTextBox", "SKU", 8);
            ConfigureFieldBox(categoryTextBox, customizableEdges17, customizableEdges18, "categoryTextBox", "Category", 9);
            ConfigureFieldBox(buyPriceTextBox, customizableEdges19, customizableEdges20, "buyPriceTextBox", "0.00", 10);
            ConfigureFieldBox(sellPriceTextBox, customizableEdges21, customizableEdges22, "sellPriceTextBox", "0.00", 11);
            ConfigureFieldBox(qtyTextBox, customizableEdges23, customizableEdges24, "qtyTextBox", "0", 12);
            ConfigureFieldBox(minStockTextBox, customizableEdges25, customizableEdges26, "minStockTextBox", "5", 13);

            // editorTitleLabel
            editorTitleLabel.BackColor = Color.FromArgb(18, 25, 39);
            editorTitleLabel.Dock = DockStyle.Top;
            editorTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            editorTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            editorTitleLabel.Location = new Point(22, 18);
            editorTitleLabel.Name = "editorTitleLabel";
            editorTitleLabel.Size = new Size(956, 32);
            editorTitleLabel.TabIndex = 2;
            editorTitleLabel.Text = "Manage Products";

            // ProductsPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(gridCard);
            Controls.Add(spacerPanel);
            Controls.Add(editorCard);
            Name = "ProductsPage";
            Size = new Size(1000, 680);

            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)productsGrid).EndInit();
            editorCard.ResumeLayout(false);
            actionsPanel.ResumeLayout(false);
            fieldsLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void ConfigureFieldLabel(Label lbl, string name, string text, int tabIndex)
        {
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(148, 163, 184);
            lbl.Margin = new Padding(0, 0, 8, 2);
            lbl.Name = name;
            lbl.TabIndex = tabIndex;
            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.BottomLeft;
        }

        private void ConfigureFieldBox(
            Guna2TextBox box,
            Guna.UI2.WinForms.Suite.CustomizableEdges edges,
            Guna.UI2.WinForms.Suite.CustomizableEdges shadowEdges,
            string name,
            string placeholder,
            int tabIndex)
        {
            box.BorderColor = Color.FromArgb(51, 65, 85);
            box.BorderRadius = 8;
            box.CustomizableEdges = edges;
            box.DefaultText = "";
            box.Dock = DockStyle.Fill;
            box.FillColor = Color.FromArgb(30, 41, 59);
            box.Font = new Font("Segoe UI", 9.5F);
            box.ForeColor = Color.White;
            box.Margin = new Padding(0, 2, 8, 2);
            box.Name = name;
            box.PlaceholderText = placeholder;
            box.SelectedText = "";
            box.ShadowDecoration.CustomizableEdges = shadowEdges;
            box.TabIndex = tabIndex;
        }

        private Guna2Panel gridCard;
        private Guna2DataGridView productsGrid;
        private Label gridTitleLabel;
        private Panel spacerPanel;
        private Guna2Panel editorCard;
        private Panel actionsPanel;
        private Guna2TextBox searchTextBox;
        private Guna2Button clearButton;
        private Guna2Button deleteButton;
        private Guna2Button updateButton;
        private Guna2Button addButton;
        private TableLayoutPanel fieldsLayout;
        private Label nameLabel;
        private Label skuLabel;
        private Label categoryLabel;
        private Label buyPriceLabel;
        private Label sellPriceLabel;
        private Label qtyLabel;
        private Label minStockLabel;
        private Guna2TextBox nameTextBox;
        private Guna2TextBox skuTextBox;
        private Guna2TextBox categoryTextBox;
        private Guna2TextBox buyPriceTextBox;
        private Guna2TextBox sellPriceTextBox;
        private Guna2TextBox qtyTextBox;
        private Guna2TextBox minStockTextBox;
        private Label editorTitleLabel;
    }
}