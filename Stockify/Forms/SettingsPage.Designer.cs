using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class SettingsPage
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
            prefsCard = new Guna2Panel();
            prefsTitleLabel = new Label();
            prefsGrid = new TableLayoutPanel();
            languageLabel = new Label();
            themeLabel = new Label();
            currencyLabel = new Label();
            lowStockLabel = new Label();
            languageComboBox = new Guna2ComboBox();
            themeComboBox = new Guna2ComboBox();
            currencyComboBox = new Guna2ComboBox();
            lowStockTextBox = new Guna2TextBox();
            saveSettingsButton = new Guna2Button();
            spacerPanel = new Panel();
            dbCard = new Guna2Panel();
            dbTitleLabel = new Label();
            dbPathLabel = new Label();
            backupButton = new Guna2Button();
            restoreButton = new Guna2Button();
            clearTxButton = new Guna2Button();
            resetDbButton = new Guna2Button();

            prefsCard.SuspendLayout();
            prefsGrid.SuspendLayout();
            dbCard.SuspendLayout();
            SuspendLayout();

            // prefsCard
            prefsCard.BorderColor = Color.FromArgb(51, 65, 85);
            prefsCard.BorderRadius = 14;
            prefsCard.BorderThickness = 1;
            prefsCard.Controls.Add(saveSettingsButton);
            prefsCard.Controls.Add(prefsGrid);
            prefsCard.Controls.Add(prefsTitleLabel);
            prefsCard.Dock = DockStyle.Top;
            prefsCard.FillColor = Color.FromArgb(18, 25, 39);
            prefsCard.Location = new Point(0, 0);
            prefsCard.Name = "prefsCard";
            prefsCard.Padding = new Padding(22, 18, 22, 18);
            prefsCard.Size = new Size(1000, 225);

            // prefsTitleLabel
            prefsTitleLabel.Dock = DockStyle.Top;
            prefsTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            prefsTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            prefsTitleLabel.Location = new Point(22, 18);
            prefsTitleLabel.Name = "prefsTitleLabel";
            prefsTitleLabel.Size = new Size(956, 32);
            prefsTitleLabel.Text = "Language, Theme & Stock Settings";

            // prefsGrid
            prefsGrid.BackColor = Color.Transparent;
            prefsGrid.ColumnCount = 4;
            prefsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            prefsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            prefsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            prefsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            prefsGrid.Controls.Add(languageLabel, 0, 0);
            prefsGrid.Controls.Add(themeLabel, 1, 0);
            prefsGrid.Controls.Add(currencyLabel, 2, 0);
            prefsGrid.Controls.Add(lowStockLabel, 3, 0);
            prefsGrid.Controls.Add(languageComboBox, 0, 1);
            prefsGrid.Controls.Add(themeComboBox, 1, 1);
            prefsGrid.Controls.Add(currencyComboBox, 2, 1);
            prefsGrid.Controls.Add(lowStockTextBox, 3, 1);
            prefsGrid.Dock = DockStyle.Top;
            prefsGrid.Location = new Point(22, 50);
            prefsGrid.Name = "prefsGrid";
            prefsGrid.RowCount = 2;
            prefsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            prefsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            prefsGrid.Size = new Size(956, 68);

            ConfigureLabel(languageLabel, "Language");
            ConfigureLabel(themeLabel, "Theme");
            ConfigureLabel(currencyLabel, "Currency");
            ConfigureLabel(lowStockLabel, "Default Low Stock");

            // languageComboBox
            ConfigureComboBox(
                languageComboBox,
                new object[] { "English", "العربية", "Türkçe", "Español", "Français" },
                new Padding(0, 2, 10, 2));
            languageComboBox.Name = "languageComboBox";

            // themeComboBox
            ConfigureComboBox(
                themeComboBox,
                new object[] { "Midnight Dark", "Slate Light", "Emerald Night", "Nordic Frost" },
                new Padding(0, 2, 10, 2));
            themeComboBox.Name = "themeComboBox";

            // currencyComboBox
            ConfigureComboBox(
                currencyComboBox,
                new object[] { "₺ TRY", "$ USD", "€ EUR", "System Default" },
                new Padding(0, 2, 10, 2));
            currencyComboBox.Name = "currencyComboBox";

            // lowStockTextBox
            lowStockTextBox.BorderColor = Color.FromArgb(51, 65, 85);
            lowStockTextBox.BorderRadius = 8;
            lowStockTextBox.Dock = DockStyle.Fill;
            lowStockTextBox.FillColor = Color.FromArgb(30, 41, 59);
            lowStockTextBox.Font = new Font("Segoe UI", 9.5F);
            lowStockTextBox.ForeColor = Color.White;
            lowStockTextBox.Margin = new Padding(0, 2, 0, 2);
            lowStockTextBox.Name = "lowStockTextBox";
            lowStockTextBox.PlaceholderText = "5";

            // saveSettingsButton
            saveSettingsButton.BorderRadius = 8;
            saveSettingsButton.Cursor = Cursors.Hand;
            saveSettingsButton.FillColor = Color.FromArgb(99, 102, 241);
            saveSettingsButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            saveSettingsButton.ForeColor = Color.White;
            saveSettingsButton.Location = new Point(22, 145);
            saveSettingsButton.Name = "saveSettingsButton";
            saveSettingsButton.Size = new Size(180, 40);
            saveSettingsButton.Text = "Save Settings";

            // spacerPanel
            spacerPanel.BackColor = Color.Transparent;
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Location = new Point(0, 225);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.Size = new Size(1000, 16);

            // dbCard
            dbCard.BorderColor = Color.FromArgb(51, 65, 85);
            dbCard.BorderRadius = 14;
            dbCard.BorderThickness = 1;
            dbCard.Controls.Add(resetDbButton);
            dbCard.Controls.Add(clearTxButton);
            dbCard.Controls.Add(restoreButton);
            dbCard.Controls.Add(backupButton);
            dbCard.Controls.Add(dbPathLabel);
            dbCard.Controls.Add(dbTitleLabel);
            dbCard.Dock = DockStyle.Fill;
            dbCard.FillColor = Color.FromArgb(18, 25, 39);
            dbCard.Location = new Point(0, 241);
            dbCard.Name = "dbCard";
            dbCard.Padding = new Padding(22, 18, 22, 18);
            dbCard.Size = new Size(1000, 439);

            // dbTitleLabel
            dbTitleLabel.Dock = DockStyle.Top;
            dbTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dbTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            dbTitleLabel.Location = new Point(22, 18);
            dbTitleLabel.Name = "dbTitleLabel";
            dbTitleLabel.Size = new Size(956, 32);
            dbTitleLabel.Text = "Database Backup, Restore & Reset";

            // dbPathLabel
            dbPathLabel.Dock = DockStyle.Top;
            dbPathLabel.Font = new Font("Segoe UI", 9.5F);
            dbPathLabel.ForeColor = Color.FromArgb(148, 163, 184);
            dbPathLabel.Location = new Point(22, 50);
            dbPathLabel.Name = "dbPathLabel";
            dbPathLabel.Size = new Size(956, 28);
            dbPathLabel.Text = "stockify.db";

            // backupButton
            backupButton.BorderRadius = 8;
            backupButton.Cursor = Cursors.Hand;
            backupButton.FillColor = Color.FromArgb(16, 185, 129);
            backupButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            backupButton.ForeColor = Color.White;
            backupButton.Location = new Point(22, 98);
            backupButton.Name = "backupButton";
            backupButton.Size = new Size(165, 40);
            backupButton.Text = "Backup";

            // restoreButton
            restoreButton.BorderRadius = 8;
            restoreButton.Cursor = Cursors.Hand;
            restoreButton.FillColor = Color.FromArgb(56, 189, 248);
            restoreButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            restoreButton.ForeColor = Color.White;
            restoreButton.Location = new Point(199, 98);
            restoreButton.Name = "restoreButton";
            restoreButton.Size = new Size(165, 40);
            restoreButton.Text = "Restore";

            // clearTxButton
            clearTxButton.BorderRadius = 8;
            clearTxButton.Cursor = Cursors.Hand;
            clearTxButton.FillColor = Color.FromArgb(245, 158, 11);
            clearTxButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            clearTxButton.ForeColor = Color.White;
            clearTxButton.Location = new Point(376, 98);
            clearTxButton.Name = "clearTxButton";
            clearTxButton.Size = new Size(215, 40);
            clearTxButton.Text = "Clear Sales & Purchases";

            // resetDbButton
            resetDbButton.BorderRadius = 8;
            resetDbButton.Cursor = Cursors.Hand;
            resetDbButton.FillColor = Color.FromArgb(239, 68, 68);
            resetDbButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            resetDbButton.ForeColor = Color.White;
            resetDbButton.Location = new Point(603, 98);
            resetDbButton.Name = "resetDbButton";
            resetDbButton.Size = new Size(185, 40);
            resetDbButton.Text = "Reset Database";

            // SettingsPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(dbCard);
            Controls.Add(spacerPanel);
            Controls.Add(prefsCard);
            Name = "SettingsPage";
            Size = new Size(1000, 680);

            prefsCard.ResumeLayout(false);
            prefsGrid.ResumeLayout(false);
            dbCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void ConfigureLabel(Label lbl, string text)
        {
            lbl.Dock = DockStyle.Fill;
            lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(148, 163, 184);
            lbl.Margin = new Padding(0, 0, 10, 2);
            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.BottomLeft;
        }

        private void ConfigureComboBox(Guna2ComboBox combo, object[] items, Padding margin)
        {
            combo.BackColor = Color.Transparent;
            combo.BorderColor = Color.FromArgb(51, 65, 85);
            combo.BorderRadius = 8;
            combo.Dock = DockStyle.Fill;
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FillColor = Color.FromArgb(30, 41, 59);
            combo.FocusedColor = Color.FromArgb(99, 102, 241);
            combo.Font = new Font("Segoe UI", 9.5F);
            combo.ForeColor = Color.White;
            combo.ItemHeight = 30;
            combo.Items.AddRange(items);
            combo.Margin = margin;
        }

        private Guna2Panel prefsCard;
        private Label prefsTitleLabel;
        private TableLayoutPanel prefsGrid;
        private Label languageLabel;
        private Label themeLabel;
        private Label currencyLabel;
        private Label lowStockLabel;
        private Guna2ComboBox languageComboBox;
        private Guna2ComboBox themeComboBox;
        private Guna2ComboBox currencyComboBox;
        private Guna2TextBox lowStockTextBox;
        private Guna2Button saveSettingsButton;
        private Panel spacerPanel;
        private Guna2Panel dbCard;
        private Label dbTitleLabel;
        private Label dbPathLabel;
        private Guna2Button backupButton;
        private Guna2Button restoreButton;
        private Guna2Button clearTxButton;
        private Guna2Button resetDbButton;
    }
}