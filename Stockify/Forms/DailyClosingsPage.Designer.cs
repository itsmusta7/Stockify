using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Stockify.Forms
{
    partial class DailyClosingsPage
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
            topCard = new Guna2Panel();
            currentDayTitleLabel = new Label();
            currentSalesLabel = new Label();
            currentInfoLabel = new Label();
            closeDayButton = new Guna2Button();
            spacerPanel = new Panel();
            historyCard = new Guna2Panel();
            historyHeaderPanel = new Panel();
            historyTitleLabel = new Label();
            deleteDayButton = new Guna2Button();
            searchTextBox = new Guna2TextBox();
            closingsGrid = new Guna2DataGridView();

            topCard.SuspendLayout();
            historyCard.SuspendLayout();
            historyHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)closingsGrid).BeginInit();
            SuspendLayout();

            // topCard
            topCard.BorderColor = Color.FromArgb(51, 65, 85);
            topCard.BorderRadius = 14;
            topCard.BorderThickness = 1;
            topCard.Controls.Add(closeDayButton);
            topCard.Controls.Add(currentInfoLabel);
            topCard.Controls.Add(currentSalesLabel);
            topCard.Controls.Add(currentDayTitleLabel);
            topCard.Dock = DockStyle.Top;
            topCard.FillColor = Color.FromArgb(18, 25, 39);
            topCard.Location = new Point(0, 0);
            topCard.Name = "topCard";
            topCard.Padding = new Padding(22, 18, 22, 18);
            topCard.Size = new Size(1000, 145);

            // currentDayTitleLabel
            currentDayTitleLabel.AutoSize = true;
            currentDayTitleLabel.BackColor = Color.Transparent;
            currentDayTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            currentDayTitleLabel.ForeColor = Color.FromArgb(148, 163, 184);
            currentDayTitleLabel.Location = new Point(22, 18);
            currentDayTitleLabel.Name = "currentDayTitleLabel";
            currentDayTitleLabel.Text = "Current Day Sales";

            // currentSalesLabel
            currentSalesLabel.AutoSize = true;
            currentSalesLabel.BackColor = Color.Transparent;
            currentSalesLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            currentSalesLabel.ForeColor = Color.FromArgb(52, 211, 153);
            currentSalesLabel.Location = new Point(20, 44);
            currentSalesLabel.Name = "currentSalesLabel";
            currentSalesLabel.Text = "₺0,00";

            // currentInfoLabel
            currentInfoLabel.AutoSize = true;
            currentInfoLabel.BackColor = Color.Transparent;
            currentInfoLabel.Font = new Font("Segoe UI", 9.5F);
            currentInfoLabel.ForeColor = Color.FromArgb(148, 163, 184);
            currentInfoLabel.Location = new Point(22, 95);
            currentInfoLabel.Name = "currentInfoLabel";
            currentInfoLabel.Text = "0 | ₺0,00 | ₺0,00";

            // closeDayButton
            closeDayButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeDayButton.BorderRadius = 10;
            closeDayButton.Cursor = Cursors.Hand;
            closeDayButton.FillColor = Color.FromArgb(99, 102, 241);
            closeDayButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            closeDayButton.ForeColor = Color.White;
            closeDayButton.Location = new Point(780, 48);
            closeDayButton.Name = "closeDayButton";
            closeDayButton.Size = new Size(195, 46);
            closeDayButton.Text = "Close Day & Reset";

            // spacerPanel
            spacerPanel.BackColor = Color.Transparent;
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Location = new Point(0, 145);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.Size = new Size(1000, 16);

            // historyCard
            historyCard.BorderColor = Color.FromArgb(51, 65, 85);
            historyCard.BorderRadius = 14;
            historyCard.BorderThickness = 1;
            historyCard.Controls.Add(closingsGrid);
            historyCard.Controls.Add(historyHeaderPanel);
            historyCard.Dock = DockStyle.Fill;
            historyCard.FillColor = Color.FromArgb(18, 25, 39);
            historyCard.Location = new Point(0, 161);
            historyCard.Name = "historyCard";
            historyCard.Padding = new Padding(22, 18, 22, 18);
            historyCard.Size = new Size(1000, 519);

            // historyHeaderPanel
            historyHeaderPanel.BackColor = Color.Transparent;
            historyHeaderPanel.Controls.Add(deleteDayButton);
            historyHeaderPanel.Controls.Add(searchTextBox);
            historyHeaderPanel.Controls.Add(historyTitleLabel);
            historyHeaderPanel.Dock = DockStyle.Top;
            historyHeaderPanel.Name = "historyHeaderPanel";
            historyHeaderPanel.Size = new Size(956, 48);

            // historyTitleLabel
            historyTitleLabel.AutoSize = true;
            historyTitleLabel.BackColor = Color.Transparent;
            historyTitleLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            historyTitleLabel.ForeColor = Color.FromArgb(248, 250, 252);
            historyTitleLabel.Location = new Point(0, 8);
            historyTitleLabel.Name = "historyTitleLabel";
            historyTitleLabel.Text = "Closed Days History";

            // deleteDayButton
            deleteDayButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            deleteDayButton.BorderRadius = 8;
            deleteDayButton.Cursor = Cursors.Hand;
            deleteDayButton.FillColor = Color.FromArgb(220, 38, 38);
            deleteDayButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            deleteDayButton.ForeColor = Color.White;
            deleteDayButton.Location = new Point(566, 4);
            deleteDayButton.Name = "deleteDayButton";
            deleteDayButton.Size = new Size(120, 36);
            deleteDayButton.Text = "Delete Day";

            // searchTextBox
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchTextBox.BorderColor = Color.FromArgb(51, 65, 85);
            searchTextBox.BorderRadius = 8;
            searchTextBox.FillColor = Color.FromArgb(30, 41, 59);
            searchTextBox.Font = new Font("Segoe UI", 9.5F);
            searchTextBox.ForeColor = Color.White;
            searchTextBox.Location = new Point(696, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search date...";
            searchTextBox.Size = new Size(260, 36);

            // closingsGrid
            closingsGrid.AllowUserToAddRows = false;
            closingsGrid.AllowUserToDeleteRows = false;
            closingsGrid.AllowUserToResizeRows = false;
            closingsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            closingsGrid.BackgroundColor = Color.FromArgb(18, 25, 39);
            closingsGrid.BorderStyle = BorderStyle.None;
            closingsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            closingsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            closingsGrid.ColumnHeadersHeight = 38;
            closingsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            closingsGrid.Dock = DockStyle.Fill;
            closingsGrid.EnableHeadersVisualStyles = false;
            closingsGrid.GridColor = Color.FromArgb(30, 41, 59);
            closingsGrid.Location = new Point(22, 66);
            closingsGrid.Name = "closingsGrid";
            closingsGrid.ReadOnly = true;
            closingsGrid.RowHeadersVisible = false;
            closingsGrid.RowTemplate.Height = 36;
            closingsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            closingsGrid.Size = new Size(956, 435);

            // DailyClosingsPage
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 25);
            Controls.Add(historyCard);
            Controls.Add(spacerPanel);
            Controls.Add(topCard);
            Name = "DailyClosingsPage";
            Size = new Size(1000, 680);

            topCard.ResumeLayout(false);
            topCard.PerformLayout();
            historyCard.ResumeLayout(false);
            historyHeaderPanel.ResumeLayout(false);
            historyHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)closingsGrid).EndInit();
            ResumeLayout(false);
        }

        private Guna2Panel topCard = null!;
        private Label currentDayTitleLabel = null!;
        private Label currentSalesLabel = null!;
        private Label currentInfoLabel = null!;
        private Guna2Button closeDayButton = null!;
        private Panel spacerPanel = null!;
        private Guna2Panel historyCard = null!;
        private Panel historyHeaderPanel = null!;
        private Label historyTitleLabel = null!;
        private Guna2Button deleteDayButton = null!;
        private Guna2TextBox searchTextBox = null!;
        private Guna2DataGridView closingsGrid = null!;
    }
}