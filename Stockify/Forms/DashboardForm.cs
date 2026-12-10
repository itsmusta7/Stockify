using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Stockify.Repositories;

namespace Stockify.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly DailyClosingRepository _dailyClosingRepository = new DailyClosingRepository();
        private readonly Font _statusBoldFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        private ProductsPage? _productsPage;
        private InventoryPage? _inventoryPage;
        private SalesPage? _salesPage;
        private PurchasesPage? _purchasesPage;
        private ReportsPage? _reportsPage;
        private DailyClosingsPage? _dailyClosingsPage;
        private SettingsPage? _settingsPage;

        private Panel? _footerPanel;
        private PictureBox? _logoPictureBox;
        private Label? _developerLabel;

        private string _currentTitleKey = "Dashboard";

        public DashboardForm()
        {
            InitializeComponent();
            AttachNavigationEvents();
            InitializeSidebarFooter();
            LoadAppIcon();
            this.Load += DashboardForm_Load;
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
            dashboardDetailsTableLayoutPanel.Margin = new Padding(0, 18, 0, 0);
            ApplyThemeAndLanguage();
            ShowDashboardView();
        }

        private void LoadAppIcon()
        {
            try
            {
                string iconIcoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.ico");
                string iconPngPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.png");

                if (File.Exists(iconIcoPath))
                {
                    this.Icon = new Icon(iconIcoPath);
                }
                else if (File.Exists(iconPngPath))
                {
                    using var bitmap = new Bitmap(iconPngPath);
                    IntPtr hIcon = bitmap.GetHicon();
                    this.Icon = Icon.FromHandle(hIcon);
                }
            }
            catch
            {
                // Ignore if icon file is missing or unreadable
            }
        }

        private void InitializeSidebarFooter()
        {
            _footerPanel = new Panel
            {
                Name = "sidebarFooterPanel",
                Dock = DockStyle.Bottom,
                Height = 64,
                Padding = new Padding(10, 8, 10, 8),
                BackColor = Color.Transparent
            };

            _logoPictureBox = new PictureBox
            {
                Name = "developerLogoPictureBox",
                Size = new Size(36, 36),
                Location = new Point(10, 14),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            var palette = SettingsPage.GetThemePalette(SettingsPage.LoadPreferences().Theme);
            RefreshFooterLogo(palette.Accent);

            _developerLabel = new Label
            {
                Name = "developerLabel",
                Text = "Developed by\nMU$TA",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = palette.TextMuted,
                BackColor = Color.Transparent,
                Location = new Point(54, 14),
                Size = new Size(140, 36),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _footerPanel.Controls.Add(_logoPictureBox);
            _footerPanel.Controls.Add(_developerLabel);
            sidebarPanel.Controls.Add(_footerPanel);
        }

        private void RefreshFooterLogo(Color accentColor)
        {
            if (_logoPictureBox == null) return;

            string mustaLogoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MU$TA.png");
            string fallbackLogoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            string? targetPath = File.Exists(mustaLogoPath)
                ? mustaLogoPath
                : (File.Exists(fallbackLogoPath) ? fallbackLogoPath : null);

            Image? oldImage = _logoPictureBox.Image;

            if (targetPath != null)
            {
                byte[] bytes = File.ReadAllBytes(targetPath);
                using var ms = new MemoryStream(bytes);
                using var loaded = Image.FromStream(ms);
                _logoPictureBox.Image = new Bitmap(loaded);
            }
            else
            {
                _logoPictureBox.Image = CreateDefaultLogoBitmap(accentColor);
            }

            oldImage?.Dispose();
        }

        private static Bitmap CreateDefaultLogoBitmap(Color accentColor)
        {
            var bmp = new Bitmap(36, 36);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var bgBrush = new SolidBrush(accentColor);
            g.FillEllipse(bgBrush, 1, 1, 34, 34);

            using var font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.White);
            var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString("M$", font, textBrush, new RectangleF(0, 0, 36, 36), sf);

            return bmp;
        }

        private static Bitmap CreateSidebarIcon(string glyph, Color color)
        {
            var bmp = new Bitmap(20, 20);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.Clear(Color.Transparent);

            using var font = new Font("Segoe MDL2 Assets", 12F, FontStyle.Regular);
            using var brush = new SolidBrush(color);
            var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(glyph, font, brush, new RectangleF(0, 0, 20, 20), sf);

            return bmp;
        }

        private void ApplyThemeAndLanguage()
        {
            var prefs = SettingsPage.LoadPreferences();
            var palette = SettingsPage.GetThemePalette(prefs.Theme);

            this.BackColor = palette.MainBg;
            contentPanel.BackColor = palette.MainBg;
            sidebarPanel.FillColor = palette.SidebarBg;
            headerPanel.FillColor = palette.SidebarBg;
            pageTitleLabel.ForeColor = palette.TextPrimary;
            pageTitleLabel.BackColor = palette.SidebarBg;

            brandTitleLabel.ForeColor = palette.TextPrimary;
            brandTitleLabel.BackColor = palette.SidebarBg;
            brandSubtitleLabel.BackColor = palette.SidebarBg;

            statsTableLayoutPanel.BackColor = Color.Transparent;
            dashboardDetailsTableLayoutPanel.BackColor = Color.Transparent;

            foreach (var card in new[]
            {
                totalProductsCard,
                stockQuantityCard,
                lowStockCard,
                totalSalesCard
            })
            {
                card.FillColor = palette.CardBg;
                card.BorderColor = palette.BorderColor;
            }

            foreach (Control ctrl in dashboardDetailsTableLayoutPanel.Controls)
            {
                if (ctrl is Guna2Panel gPanel)
                {
                    gPanel.FillColor = palette.CardBg;
                    gPanel.BorderColor = palette.BorderColor;
                }
                else if (ctrl is Panel panel)
                {
                    panel.BackColor = palette.CardBg;
                }
            }

            totalProductsTitleLabel.ForeColor = palette.TextMuted;
            totalProductsTitleLabel.BackColor = palette.CardBg;
            stockQuantityTitleLabel.ForeColor = palette.TextMuted;
            stockQuantityTitleLabel.BackColor = palette.CardBg;
            lowStockTitleLabel.ForeColor = palette.TextMuted;
            lowStockTitleLabel.BackColor = palette.CardBg;
            totalSalesTitleLabel.ForeColor = palette.TextMuted;
            totalSalesTitleLabel.BackColor = palette.CardBg;

            recentActivityTitleLabel.ForeColor = palette.TextPrimary;
            recentActivityTitleLabel.BackColor = palette.CardBg;
            inventoryOverviewTitleLabel.ForeColor = palette.TextPrimary;
            inventoryOverviewTitleLabel.BackColor = palette.CardBg;

            totalProductsValueLabel.ForeColor = palette.TextPrimary;
            totalProductsValueLabel.BackColor = palette.CardBg;
            stockQuantityValueLabel.ForeColor = palette.TextPrimary;
            stockQuantityValueLabel.BackColor = palette.CardBg;
            lowStockValueLabel.ForeColor = Color.FromArgb(248, 113, 113);
            lowStockValueLabel.BackColor = palette.CardBg;
            totalSalesValueLabel.ForeColor = Color.FromArgb(52, 211, 153);
            totalSalesValueLabel.BackColor = palette.CardBg;

            ApplyLabelsByLanguage();
            pageTitleLabel.Text = GetLocalizedPageTitle(_currentTitleKey);

            Guna2Button activeNavButton = _currentTitleKey switch
            {
                "Products" => productsButton,
                "Inventory" => inventoryButton,
                "Sales" => salesButton,
                "Purchases" => purchasesButton,
                "Reports" => reportsButton,
                "Daily Closings" => dailyClosingsButton,
                "Settings" => settingsButton,
                _ => dashboardButton
            };
            StyleSidebarButtons(palette, activeNavButton);

            ConfigureGridStyle(recentActivityDataGridView, palette);
            ConfigureGridStyle(inventoryOverviewDataGridView, palette);

            if (_settingsPage != null) _settingsPage.LoadSettings();
            if (_productsPage != null) _productsPage.LoadProducts();
            if (_inventoryPage != null) _inventoryPage.LoadInventory();
            if (_salesPage != null) _salesPage.LoadData();
            if (_purchasesPage != null) _purchasesPage.LoadData();
            if (_reportsPage != null) _reportsPage.LoadReports();
            if (_dailyClosingsPage != null) _dailyClosingsPage.LoadData();
        }

        private string GetLocalizedPageTitle(string key)
        {
            string lang = SettingsPage.AppLocalization.CurrentLanguage;
            if (key == "Daily Closings")
            {
                return lang switch
                {
                    "العربية" => "إغلاق الأيام",
                    "Türkçe" => "Gün Kapanışları",
                    "Español" => "Cierres Diarios",
                    "Français" => "Clôtures Journalières",
                    _ => "Daily Closings"
                };
            }
            return SettingsPage.AppLocalization.T(key);
        }

        private void ApplyLabelsByLanguage()
        {
            string lang = SettingsPage.AppLocalization.CurrentLanguage;

            dashboardButton.Text = SettingsPage.AppLocalization.T("Dashboard");
            productsButton.Text = SettingsPage.AppLocalization.T("Products");
            inventoryButton.Text = SettingsPage.AppLocalization.T("Inventory");
            salesButton.Text = SettingsPage.AppLocalization.T("Sales");
            purchasesButton.Text = SettingsPage.AppLocalization.T("Purchases");
            reportsButton.Text = SettingsPage.AppLocalization.T("Reports");
            settingsButton.Text = SettingsPage.AppLocalization.T("Settings");

            dailyClosingsButton.Text = lang switch
            {
                "العربية" => "إغلاق الأيام",
                "Türkçe" => "Gün Kapanışları",
                "Español" => "Cierres Diarios",
                "Français" => "Clôtures Journalières",
                _ => "Daily Closings"
            };

            totalProductsTitleLabel.Text = SettingsPage.AppLocalization.T("Total Products");
            stockQuantityTitleLabel.Text = SettingsPage.AppLocalization.T("Stock Quantity");
            lowStockTitleLabel.Text = SettingsPage.AppLocalization.T("Low Stock");
            totalSalesTitleLabel.Text = SettingsPage.AppLocalization.T("Total Sales");
            recentActivityTitleLabel.Text = SettingsPage.AppLocalization.T("Recent Activity");
            inventoryOverviewTitleLabel.Text = SettingsPage.AppLocalization.T("Inventory Overview");
        }

        private void LoadDashboardData()
        {
            var summary = _productRepository.GetDashboardSummary();
            var products = _productRepository.GetAll();
            var todaySummary = _dailyClosingRepository.GetCurrentDaySummary();
            string lang = SettingsPage.AppLocalization.CurrentLanguage;

            totalProductsValueLabel.Text = summary.TotalProducts.ToString();
            stockQuantityValueLabel.Text = summary.TotalStockQuantity.ToString();
            lowStockValueLabel.Text = summary.LowStockCount.ToString();
            totalSalesValueLabel.Text = SettingsPage.FormatMoney(todaySummary.TotalSales);

            string lowText = SettingsPage.AppLocalization.T("Low Stock");
            string okText = SettingsPage.AppLocalization.T("In Stock");

            inventoryOverviewDataGridView.DataSource = null;
            inventoryOverviewDataGridView.AutoGenerateColumns = true;
            inventoryOverviewDataGridView.DataSource = products.Select(p => new
            {
                p.Sku,
                p.Name,
                p.Category,
                p.Quantity,
                Price = SettingsPage.FormatMoney(p.SalePrice),
                Status = p.Quantity <= p.MinStockLevel ? lowText : okText
            }).ToList();

            if (inventoryOverviewDataGridView.Columns["Sku"] is DataGridViewColumn skuCol)
                skuCol.FillWeight = 16;
            if (inventoryOverviewDataGridView.Columns["Name"] is DataGridViewColumn nameCol)
                nameCol.FillWeight = 32;
            if (inventoryOverviewDataGridView.Columns["Category"] is DataGridViewColumn catCol)
                catCol.FillWeight = 18;
            if (inventoryOverviewDataGridView.Columns["Quantity"] is DataGridViewColumn qtyCol)
                qtyCol.FillWeight = 10;
            if (inventoryOverviewDataGridView.Columns["Price"] is DataGridViewColumn priceCol)
                priceCol.FillWeight = 12;
            if (inventoryOverviewDataGridView.Columns["Status"] is DataGridViewColumn statusCol)
                statusCol.FillWeight = 12;

            foreach (DataGridViewRow row in inventoryOverviewDataGridView.Rows)
            {
                if (row.Cells["Status"] is not DataGridViewCell statusCell) continue;
                var status = statusCell.Value?.ToString();

                if (status == lowText || status == "Low Stock")
                {
                    statusCell.Style.ForeColor = Color.FromArgb(248, 113, 113);
                    statusCell.Style.Font = _statusBoldFont;
                }
                else
                {
                    statusCell.Style.ForeColor = Color.FromArgb(52, 211, 153);
                    statusCell.Style.Font = _statusBoldFont;
                }
            }

            recentActivityDataGridView.DataSource = null;
            recentActivityDataGridView.AutoGenerateColumns = true;
            recentActivityDataGridView.DataSource = products.Take(8).Select(p => new
            {
                Activity = lang switch
                {
                    "العربية" => $"إضافة {p.Name}",
                    "Türkçe" => $"{p.Name} eklendi",
                    "Español" => $"Añadido {p.Name}",
                    "Français" => $"Ajouté {p.Name}",
                    _ => $"Added {p.Name}"
                },
                Qty = $"+{p.Quantity}",
                Date = p.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            }).ToList();
        }

        private void AttachNavigationEvents()
        {
            dashboardButton.Click += (_, _) => ShowDashboardView();
            productsButton.Click += (_, _) => ShowProductsView();
            inventoryButton.Click += (_, _) => ShowInventoryView();
            salesButton.Click += (_, _) => ShowSalesView();
            purchasesButton.Click += (_, _) => ShowPurchasesView();
            reportsButton.Click += (_, _) => ShowReportsView();
            dailyClosingsButton.Click += (_, _) => ShowDailyClosingsView();
            settingsButton.Click += (_, _) => ShowSettingsView();
        }

        private void EnsureNavSpacers()
        {
            Guna2Button[] orderedTopToBottom =
            {
                dashboardButton,
                productsButton,
                inventoryButton,
                salesButton,
                purchasesButton,
                reportsButton,
                dailyClosingsButton,
                settingsButton
            };

            sidebarPanel.SuspendLayout();
            try
            {
                foreach (var btn in orderedTopToBottom)
                {
                    btn.Visible = true;
                }

                for (int i = 0; i < orderedTopToBottom.Length - 1; i++)
                {
                    var currentBtn = orderedTopToBottom[i];
                    string spacerName = $"navSpacer_{currentBtn.Name}";

                    Panel? spacer = sidebarPanel.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == spacerName);
                    if (spacer == null)
                    {
                        spacer = new Panel
                        {
                            Name = spacerName,
                            Dock = DockStyle.Top,
                            Size = new Size(196, 12),
                            MinimumSize = new Size(0, 12),
                            MaximumSize = new Size(0, 12),
                            Margin = Padding.Empty,
                            Padding = Padding.Empty,
                            BackColor = Color.Transparent
                        };
                        sidebarPanel.Controls.Add(spacer);
                    }
                    else
                    {
                        spacer.Dock = DockStyle.Top;
                        spacer.Height = 12;
                        spacer.MinimumSize = new Size(0, 12);
                        spacer.MaximumSize = new Size(0, 12);
                        spacer.Margin = Padding.Empty;
                        spacer.Padding = Padding.Empty;
                        spacer.BackColor = Color.Transparent;
                    }
                }

                var layoutTopToBottom = new Control[]
                {
                    brandTitleLabel,
                    brandSubtitleLabel,
                    dashboardButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_dashboardButton"),
                    productsButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_productsButton"),
                    inventoryButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_inventoryButton"),
                    salesButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_salesButton"),
                    purchasesButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_purchasesButton"),
                    reportsButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_reportsButton"),
                    dailyClosingsButton,
                    sidebarPanel.Controls.OfType<Panel>().First(p => p.Name == "navSpacer_dailyClosingsButton"),
                    settingsButton
                };

                int totalControls = sidebarPanel.Controls.Count;
                for (int i = 0; i < layoutTopToBottom.Length; i++)
                {
                    int targetIndex = Math.Max(0, totalControls - 1 - i);
                    sidebarPanel.Controls.SetChildIndex(layoutTopToBottom[i], targetIndex);
                }

                if (_footerPanel != null)
                {
                    sidebarPanel.Controls.SetChildIndex(_footerPanel, 0);
                }
            }
            finally
            {
                sidebarPanel.ResumeLayout(true);
            }
        }

        private void StyleSidebarButtons(SettingsPage.ThemePalette palette, Guna2Button activeBtn)
        {
            Guna2Button[] allButtons =
            {
                dashboardButton,
                productsButton,
                inventoryButton,
                salesButton,
                purchasesButton,
                reportsButton,
                dailyClosingsButton,
                settingsButton
            };

            Color hoverBg = Color.FromArgb(55, palette.Accent);

            foreach (var btn in allButtons)
            {
                bool selected = btn == activeBtn;

                btn.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.DefaultButton;
                btn.Checked = false;
                btn.Animated = false;
                btn.BackColor = Color.Transparent;
                btn.Height = 44;
                btn.MinimumSize = new Size(0, 44);
                btn.MaximumSize = new Size(0, 44);
                btn.Margin = Padding.Empty;
                btn.BorderRadius = 9;
                btn.BorderThickness = 0;
                btn.Cursor = Cursors.Hand;

                btn.FillColor = selected ? palette.Accent : Color.Transparent;
                btn.ForeColor = selected ? Color.White : palette.TextMuted;

                btn.Font = new Font(
                    "Segoe UI",
                    9.5F,
                    selected ? FontStyle.Bold : FontStyle.Regular
                );

                Color iconColor = selected ? Color.White : palette.TextMuted;
                string glyph = btn.Name switch
                {
                    "dashboardButton" => "\uE80F",
                    "productsButton" => "\uE7BF",
                    "inventoryButton" => "\uE7B8",
                    "salesButton" => "\uE8C7",
                    "purchasesButton" => "\uE719",
                    "reportsButton" => "\uE9D9",
                    "dailyClosingsButton" => "\uE823",
                    "settingsButton" => "\uE713",
                    _ => "\uE80F"
                };

                btn.Image?.Dispose();
                btn.Image = CreateSidebarIcon(glyph, iconColor);
                btn.ImageSize = new Size(18, 18);
                btn.ImageAlign = HorizontalAlignment.Left;
                btn.ImageOffset = new Point(6, 0);
                btn.TextAlign = HorizontalAlignment.Left;
                btn.TextOffset = new Point(14, 0);

                btn.HoverState.FillColor = selected ? palette.Accent : hoverBg;
                btn.HoverState.ForeColor = Color.White;

                btn.PressedColor = selected ? palette.Accent : hoverBg;

                btn.CheckedState.FillColor = selected ? palette.Accent : Color.Transparent;
                btn.CheckedState.ForeColor = selected ? Color.White : palette.TextMuted;
            }

            if (_developerLabel != null)
            {
                _developerLabel.ForeColor = palette.TextMuted;
            }

            RefreshFooterLogo(palette.Accent);
            EnsureNavSpacers();
        }

        private void SetActiveNav(Guna2Button activeBtn, string titleKey)
        {
            _currentTitleKey = titleKey;
            var palette = SettingsPage.GetThemePalette(SettingsPage.LoadPreferences().Theme);

            pageTitleLabel.Text = GetLocalizedPageTitle(titleKey);
            StyleSidebarButtons(palette, activeBtn);
        }

        private void HideAllSubViews()
        {
            statsTableLayoutPanel.Visible = false;
            dashboardDetailsTableLayoutPanel.Visible = false;

            if (_productsPage != null) _productsPage.Visible = false;
            if (_inventoryPage != null) _inventoryPage.Visible = false;
            if (_salesPage != null) _salesPage.Visible = false;
            if (_purchasesPage != null) _purchasesPage.Visible = false;
            if (_reportsPage != null) _reportsPage.Visible = false;
            if (_dailyClosingsPage != null) _dailyClosingsPage.Visible = false;
            if (_settingsPage != null) _settingsPage.Visible = false;
        }

        private void ShowDashboardView()
        {
            SetActiveNav(dashboardButton, "Dashboard");
            HideAllSubViews();

            statsTableLayoutPanel.Visible = true;
            dashboardDetailsTableLayoutPanel.Visible = true;

            LoadDashboardData();
        }

        private void ShowProductsView()
        {
            SetActiveNav(productsButton, "Products");
            HideAllSubViews();

            if (_productsPage == null)
            {
                _productsPage = new ProductsPage { Dock = DockStyle.Fill };
                contentPanel.Controls.Add(_productsPage);
            }

            _productsPage.Visible = true;
            _productsPage.BringToFront();
            _productsPage.LoadProducts();
        }

        private void ShowInventoryView()
        {
            SetActiveNav(inventoryButton, "Inventory");
            HideAllSubViews();

            if (_inventoryPage == null)
            {
                _inventoryPage = new InventoryPage { Dock = DockStyle.Fill };
                contentPanel.Controls.Add(_inventoryPage);
            }

            _inventoryPage.Visible = true;
            _inventoryPage.BringToFront();
            _inventoryPage.LoadInventory();
        }

        private void ShowSalesView()
        {
            SetActiveNav(salesButton, "Sales");
            HideAllSubViews();

            if (_salesPage == null)
            {
                _salesPage = new SalesPage { Dock = DockStyle.Fill };
                contentPanel.Controls.Add(_salesPage);
            }

            _salesPage.Visible = true;
            _salesPage.BringToFront();
            _salesPage.LoadData();
        }

        private void ShowPurchasesView()
        {
            SetActiveNav(purchasesButton, "Purchases");
            HideAllSubViews();

            if (_purchasesPage == null)
            {
                _purchasesPage = new PurchasesPage { Dock = DockStyle.Fill };
                contentPanel.Controls.Add(_purchasesPage);
            }

            _purchasesPage.Visible = true;
            _purchasesPage.BringToFront();
            _purchasesPage.LoadData();
        }

        private void ShowReportsView()
        {
            SetActiveNav(reportsButton, "Reports");
            HideAllSubViews();

            if (_reportsPage == null)
            {
                _reportsPage = new ReportsPage { Dock = DockStyle.Fill };
                contentPanel.Controls.Add(_reportsPage);
            }

            _reportsPage.Visible = true;
            _reportsPage.BringToFront();
            _reportsPage.LoadReports();
        }

        private void ShowDailyClosingsView()
        {
            SetActiveNav(dailyClosingsButton, "Daily Closings");
            HideAllSubViews();

            if (_dailyClosingsPage == null)
            {
                _dailyClosingsPage = new DailyClosingsPage { Dock = DockStyle.Fill };
                _dailyClosingsPage.DayClosed += () =>
                {
                    if (statsTableLayoutPanel.Visible)
                        LoadDashboardData();
                };
                contentPanel.Controls.Add(_dailyClosingsPage);
            }

            _dailyClosingsPage.Visible = true;
            _dailyClosingsPage.BringToFront();
            _dailyClosingsPage.LoadData();
        }

        private void ShowSettingsView()
        {
            SetActiveNav(settingsButton, "Settings");
            HideAllSubViews();

            if (_settingsPage == null)
            {
                _settingsPage = new SettingsPage { Dock = DockStyle.Fill };
                _settingsPage.SettingsUpdated += () =>
                {
                    ApplyThemeAndLanguage();
                    if (statsTableLayoutPanel.Visible)
                    {
                        LoadDashboardData();
                    }
                };
                contentPanel.Controls.Add(_settingsPage);
            }

            _settingsPage.Visible = true;
            _settingsPage.BringToFront();
            _settingsPage.LoadSettings();
        }

        private void ConfigureGridStyle(DataGridView grid, SettingsPage.ThemePalette palette)
        {
            Color selectionBg = palette.Accent;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = palette.CardBg;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = palette.BorderColor;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ScrollBars = ScrollBars.Vertical;

            grid.ColumnHeadersDefaultCellStyle.BackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.InputBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = palette.TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.DefaultCellStyle.BackColor = palette.CardBg;
            grid.DefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = selectionBg;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.AlternatingRowsDefaultCellStyle.BackColor = palette.AltRowBg;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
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