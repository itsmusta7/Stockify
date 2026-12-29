using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.Sqlite;
using Stockify.Data;

namespace Stockify.Forms
{
    public partial class SettingsPage : UserControl
    {
        public event Action? SettingsUpdated;

        private static readonly string SettingsFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "stockify_settings.json");

        private static AppPreferences? _cachedPreferences;

        public SettingsPage()
        {
            InitializeComponent();
            BindEvents();
            LoadSettings();
        }

        public void LoadSettings()
        {
            var prefs = LoadPreferences();

            languageComboBox.SelectedIndex = languageComboBox.Items.IndexOf(prefs.Language) >= 0
                ? languageComboBox.Items.IndexOf(prefs.Language) : 0;

            themeComboBox.SelectedIndex = themeComboBox.Items.IndexOf(prefs.Theme) >= 0
                ? themeComboBox.Items.IndexOf(prefs.Theme) : 0;

            currencyComboBox.SelectedIndex = currencyComboBox.Items.IndexOf(prefs.Currency) >= 0
                ? currencyComboBox.Items.IndexOf(prefs.Currency) : 0;

            lowStockTextBox.Text = prefs.DefaultLowStockLevel.ToString();
            dbPathLabel.Text = GetDatabaseFilePath();

            ApplyLocalization(prefs.Language);
            ApplyPageTheme(prefs.Theme);
        }

        public void ApplyPageTheme(string theme)
        {
            var palette = GetThemePalette(theme);

            this.BackColor = palette.MainBg;
            spacerPanel.BackColor = Color.Transparent;
            prefsGrid.BackColor = Color.Transparent;

            prefsCard.FillColor = palette.CardBg;
            prefsCard.BorderColor = palette.BorderColor;
            dbCard.FillColor = palette.CardBg;
            dbCard.BorderColor = palette.BorderColor;

            prefsTitleLabel.BackColor = palette.CardBg;
            prefsTitleLabel.ForeColor = palette.TextPrimary;
            dbTitleLabel.BackColor = palette.CardBg;
            dbTitleLabel.ForeColor = palette.TextPrimary;
            dbPathLabel.BackColor = palette.CardBg;
            dbPathLabel.ForeColor = palette.TextMuted;

            languageLabel.BackColor = palette.CardBg;
            languageLabel.ForeColor = palette.TextMuted;
            themeLabel.BackColor = palette.CardBg;
            themeLabel.ForeColor = palette.TextMuted;
            currencyLabel.BackColor = palette.CardBg;
            currencyLabel.ForeColor = palette.TextMuted;
            lowStockLabel.BackColor = palette.CardBg;
            lowStockLabel.ForeColor = palette.TextMuted;

            lowStockTextBox.FillColor = palette.InputBg;
            lowStockTextBox.ForeColor = palette.TextPrimary;
            lowStockTextBox.BorderColor = palette.BorderColor;

            foreach (var combo in new[] { languageComboBox, themeComboBox, currencyComboBox })
            {
                combo.FillColor = palette.InputBg;
                combo.ForeColor = palette.TextPrimary;
                combo.BorderColor = palette.BorderColor;
                combo.FocusedColor = palette.Accent;
            }

            saveSettingsButton.FillColor = palette.Accent;
        }

        private void ApplyLocalization(string language)
        {
            if (language == "العربية")
            {
                prefsTitleLabel.Text = "اللغة والمظهر وتنسيق العملة والمخزون";
                languageLabel.Text = "اللغة";
                themeLabel.Text = "المظهر";
                currencyLabel.Text = "العملة";
                lowStockLabel.Text = "حد المخزون المنخفض";
                saveSettingsButton.Text = "حفظ الإعدادات";

                dbTitleLabel.Text = "النسخ الاحتياطي والاستعادة وإعادة الضبط";
                backupButton.Text = "نسخ احتياطي";
                restoreButton.Text = "استعادة";
                clearTxButton.Text = "تنظيف المبيعات والمشتريات";
                resetDbButton.Text = "إعادة ضبط القاعدة";
            }
            else if (language == "Türkçe")
            {
                prefsTitleLabel.Text = "Dil, Tema, Para Birimi ve Stok Ayarları";
                languageLabel.Text = "Dil";
                themeLabel.Text = "Tema";
                currencyLabel.Text = "Para Birimi";
                lowStockLabel.Text = "Varsayılan Düşük Stok";
                saveSettingsButton.Text = "Ayarları Kaydet";

                dbTitleLabel.Text = "Veritabanı Yedekleme, Geri Yükleme ve Sıfırlama";
                backupButton.Text = "Yedekle";
                restoreButton.Text = "Geri Yükle";
                clearTxButton.Text = "Satış ve Alışları Temizle";
                resetDbButton.Text = "Veritabanını Sıfırla";
            }
            else if (language == "Español")
            {
                prefsTitleLabel.Text = "Idioma, Tema, Moneda y Stock";
                languageLabel.Text = "Idioma";
                themeLabel.Text = "Tema";
                currencyLabel.Text = "Moneda";
                lowStockLabel.Text = "Stock Mínimo";
                saveSettingsButton.Text = "Guardar Ajustes";

                dbTitleLabel.Text = "Copia, Restauración y Reinicio de BD";
                backupButton.Text = "Respaldar";
                restoreButton.Text = "Restaurar";
                clearTxButton.Text = "Limpiar Ventas y Compras";
                resetDbButton.Text = "Reiniciar BD";
            }
            else if (language == "Français")
            {
                prefsTitleLabel.Text = "Langue, Thème, Devise et Stock";
                languageLabel.Text = "Langue";
                themeLabel.Text = "Thème";
                currencyLabel.Text = "Devise";
                lowStockLabel.Text = "Stock Minimum";
                saveSettingsButton.Text = "Enregistrer";

                dbTitleLabel.Text = "Sauvegarde, Restauration et Réinitialisation";
                backupButton.Text = "Sauvegarder";
                restoreButton.Text = "Restaurer";
                clearTxButton.Text = "Vider Ventes et Achats";
                resetDbButton.Text = "Réinitialiser BD";
            }
            else
            {
                prefsTitleLabel.Text = "Language, Theme & Stock Settings";
                languageLabel.Text = "Language";
                themeLabel.Text = "Theme";
                currencyLabel.Text = "Currency";
                lowStockLabel.Text = "Default Low Stock";
                saveSettingsButton.Text = "Save Settings";

                dbTitleLabel.Text = "Database Backup, Restore & Reset";
                backupButton.Text = "Backup";
                restoreButton.Text = "Restore";
                clearTxButton.Text = "Clear Sales & Purchases";
                resetDbButton.Text = "Reset Database";
            }
        }

        private void BindEvents()
        {
            saveSettingsButton.Click += (_, _) => SavePreferences();
            backupButton.Click += (_, _) => BackupDatabase();
            restoreButton.Click += (_, _) => RestoreDatabase();
            clearTxButton.Click += (_, _) => ClearSalesAndPurchases();
            resetDbButton.Click += (_, _) => ResetEntireDatabase();
        }

        private void SavePreferences()
        {
            string lang = languageComboBox.SelectedItem?.ToString() ?? "English";

            if (!int.TryParse(lowStockTextBox.Text.Trim(), out int lowStock) || lowStock < 0)
            {
                string msg = lang switch
                {
                    "العربية" => "أدخل رقماً صحيحاً غير سالب لحد المخزون المنخفض.",
                    "Türkçe" => "Düşük stok sınırı için geçerli bir pozitif tam sayı girin.",
                    "Español" => "Ingrese un nivel de stock mínimo válido mayor o igual a 0.",
                    "Français" => "Entrez un seuil de stock minimum valide supérieur ou égal à 0.",
                    _ => "Enter a valid non-negative low stock level."
                };

                MessageBox.Show(msg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var prefs = new AppPreferences
            {
                Language = lang,
                Theme = themeComboBox.SelectedItem?.ToString() ?? "Midnight Dark",
                Currency = currencyComboBox.SelectedItem?.ToString() ?? "₺ TRY",
                DefaultLowStockLevel = lowStock
            };

            try
            {
                File.WriteAllText(SettingsFilePath, JsonSerializer.Serialize(prefs, new JsonSerializerOptions { WriteIndented = true }));
                _cachedPreferences = prefs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save settings: {ex.Message}", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplyLocalization(prefs.Language);
            ApplyPageTheme(prefs.Theme);
            SettingsUpdated?.Invoke();

            string savedMsg = prefs.Language switch
            {
                "العربية" => "تم حفظ الإعدادات بنجاح.",
                "Türkçe" => "Ayarlar başarıyla kaydedildi.",
                "Español" => "Ajustes guardados correctamente.",
                "Français" => "Paramètres enregistrés avec succès.",
                _ => "Settings saved successfully."
            };

            MessageBox.Show(savedMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BackupDatabase()
        {
            string lang = LoadPreferences().Language;
            string dbPath = GetDatabaseFilePath();

            if (!File.Exists(dbPath))
            {
                string notFound = lang switch
                {
                    "العربية" => "ملف قاعدة البيانات غير موجود بعد.",
                    "Türkçe" => "Veritabanı dosyası henüz bulunamadı.",
                    "Español" => "No se encontró el archivo de base de datos.",
                    "Français" => "Fichier de base de données introuvable.",
                    _ => "Database file not found."
                };
                MessageBox.Show(notFound, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "SQLite Database (*.db)|*.db",
                FileName = $"stockify_backup_{DateTime.Now:yyyyMMdd_HHmm}.db"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                SqliteConnection.ClearAllPools();
                File.Copy(dbPath, sfd.FileName, overwrite: true);

                string done = lang switch
                {
                    "العربية" => "تم إنشاء النسخة الاحتياطية بنجاح.",
                    "Türkçe" => "Yedek başarıyla oluşturuldu.",
                    "Español" => "Copia de seguridad creada.",
                    "Français" => "Sauvegarde créée avec succès.",
                    _ => "Database backup created."
                };
                MessageBox.Show(done, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Backup failed: {ex.Message}", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestoreDatabase()
        {
            string lang = LoadPreferences().Language;
            string dbPath = GetDatabaseFilePath();

            using var ofd = new OpenFileDialog
            {
                Filter = "SQLite Database (*.db)|*.db"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            if (!DatabaseInitializer.IsValidDatabase(ofd.FileName, out string validationError))
            {
                string invalidMsg = lang switch
                {
                    "العربية" => $"ملف قاعدة البيانات غير صالح:\n{validationError}",
                    _ => validationError
                };
                MessageBox.Show(invalidMsg, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string confirmText = lang switch
            {
                "العربية" => "سيتم استبدال بيانات قاعدة البيانات الحالية بالنسخة المختارة. هل تريد المتابعة؟",
                "Türkçe" => "Mevcut veritabanı seçili yedekle değiştirilecek. Devam edilsin mi?",
                "Español" => "Se sobrescribirán los datos actuales de la base de datos. ¿Continuar?",
                "Français" => "Les données actuelles seront remplacées par la sauvegarde. Continuer ?",
                _ => "Restoring will overwrite current database data. Continue?"
            };

            if (MessageBox.Show(confirmText, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string tempBackup = dbPath + ".restore_bak";
            bool hadExisting = File.Exists(dbPath);
            try
            {
                SqliteConnection.ClearAllPools();
                if (hadExisting)
                {
                    File.Copy(dbPath, tempBackup, overwrite: true);
                }

                File.Copy(ofd.FileName, dbPath, overwrite: true);
                DatabaseInitializer.Initialize();

                if (File.Exists(tempBackup))
                {
                    File.Delete(tempBackup);
                }

                SettingsUpdated?.Invoke();

                string done = lang switch
                {
                    "العربية" => "تمت استعادة قاعدة البيانات بنجاح.",
                    "Türkçe" => "Veritabanı geri yüklendi.",
                    "Español" => "Base de datos restaurada.",
                    "Français" => "Base de données restaurée.",
                    _ => "Database restored."
                };
                MessageBox.Show(done, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                try
                {
                    SqliteConnection.ClearAllPools();
                    if (hadExisting && File.Exists(tempBackup))
                    {
                        File.Copy(tempBackup, dbPath, overwrite: true);
                        File.Delete(tempBackup);
                    }
                }
                catch
                {
                    // Best-effort rollback
                }

                MessageBox.Show($"Restore failed: {ex.Message}", "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSalesAndPurchases()
        {
            string lang = LoadPreferences().Language;

            string q1 = lang switch
            {
                "العربية" => "هل أنت متأكد من حذف جميع سجلات المبيعات والمشتريات؟",
                "Türkçe" => "Tüm satış ve alış kayıtları silinsin mi?",
                "Español" => "¿Eliminar todos los registros de ventas y compras?",
                "Français" => "Supprimer tous les enregistrements de ventes et d'achats ?",
                _ => "Delete all Sales and Purchases records?"
            };

            string q2 = lang switch
            {
                "العربية" => "تأكيد نهائي: لا يمكن التراجع عن هذا الإجراء.",
                "Türkçe" => "Son onay: Bu işlem geri alınamaz.",
                "Español" => "Confirmación final: esta acción no se puede deshacer.",
                "Français" => "Confirmation finale : cette action est irréversible.",
                _ => "Final confirmation: this cannot be undone."
            };

            if (MessageBox.Show(q1, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (MessageBox.Show(q2, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) != DialogResult.Yes) return;

            SqliteConnection.ClearAllPools();
            using var connection = DatabaseInitializer.OpenConnection();
            using var tx = connection.BeginTransaction();

            try
            {
                using var cmdSales = new SqliteCommand("DELETE FROM Sales;", connection, tx);
                using var cmdPurchases = new SqliteCommand("DELETE FROM Purchases;", connection, tx);
                using var cmdClosings = new SqliteCommand("DELETE FROM DailyClosings;", connection, tx);
                cmdSales.ExecuteNonQuery();
                cmdPurchases.ExecuteNonQuery();
                cmdClosings.ExecuteNonQuery();
                tx.Commit();

                SettingsUpdated?.Invoke();
                string done = lang switch
                {
                    "العربية" => "تم تنظيف سجلات المبيعات والمشتريات وإغلاق الأيام.",
                    "Türkçe" => "Satış, alış ve gün kapanışı kayıtları temizlendi.",
                    "Español" => "Ventas, compras y cierres eliminados.",
                    "Français" => "Ventes, achats et clôtures effacés.",
                    _ => "Sales, Purchases, and Daily Closings cleared."
                };
                MessageBox.Show(done, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetEntireDatabase()
        {
            string lang = LoadPreferences().Language;

            string q1 = lang switch
            {
                "العربية" => "تحذير: سيتم مسح جميع المنتجات والمبيعات والمشتريات!",
                "Türkçe" => "Uyarı: Tüm ürünler, satışlar ve alışlar silinecek!",
                "Español" => "¡Advertencia: se borrarán todos los productos, ventas y compras!",
                "Français" => "Attention : tous les produits, ventes et achats seront supprimés !",
                _ => "Warning: this will wipe all products, sales, and purchases!"
            };

            string q2 = lang switch
            {
                "العربية" => "تأكيد نهائي لإعادة ضبط قاعدة البيانات بالكامل.",
                "Türkçe" => "Veritabanını tamamen sıfırlamak için onaylayın.",
                "Español" => "Confirmación final para reiniciar toda la base de datos.",
                "Français" => "Confirmation finale pour réinitialiser la base de données.",
                _ => "Final confirmation to permanently reset the database."
            };

            if (MessageBox.Show(q1, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (MessageBox.Show(q2, "Stockify", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) != DialogResult.Yes) return;

            SqliteConnection.ClearAllPools();
            using var connection = DatabaseInitializer.OpenConnection();
            using var tx = connection.BeginTransaction();

            try
            {
                using var cmdSales = new SqliteCommand("DELETE FROM Sales;", connection, tx);
                using var cmdPurchases = new SqliteCommand("DELETE FROM Purchases;", connection, tx);
                using var cmdClosings = new SqliteCommand("DELETE FROM DailyClosings;", connection, tx);
                using var cmdProducts = new SqliteCommand("DELETE FROM Products;", connection, tx);
                cmdSales.ExecuteNonQuery();
                cmdPurchases.ExecuteNonQuery();
                cmdClosings.ExecuteNonQuery();
                cmdProducts.ExecuteNonQuery();

                using var cmdSeq = new SqliteCommand(
                    "DELETE FROM sqlite_sequence WHERE name IN ('Products', 'Sales', 'Purchases', 'DailyClosings');",
                    connection,
                    tx);
                cmdSeq.ExecuteNonQuery();

                tx.Commit();

                DatabaseInitializer.Initialize();
                SettingsUpdated?.Invoke();

                string done = lang switch
                {
                    "العربية" => "تمت إعادة ضبط قاعدة البيانات بنجاح.",
                    "Türkçe" => "Veritabanı sıfırlandı.",
                    "Español" => "Base de datos reiniciada.",
                    "Français" => "Base de données réinitialisée.",
                    _ => "Database reset completed."
                };
                MessageBox.Show(done, "Stockify", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static AppPreferences LoadPreferences()
        {
            if (_cachedPreferences != null) return _cachedPreferences;

            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    var loaded = JsonSerializer.Deserialize<AppPreferences>(File.ReadAllText(SettingsFilePath));
                    if (loaded != null)
                    {
                        _cachedPreferences = loaded;
                        return _cachedPreferences;
                    }
                }
            }
            catch
            {
                // Fallback
            }

            _cachedPreferences = new AppPreferences();
            return _cachedPreferences;
        }

        public static string FormatMoney(decimal amount)
        {
            string currency = LoadPreferences().Currency;
            return currency switch
            {
                "₺ TRY" => $"₺{amount.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"))}",
                "$ USD" => $"${amount.ToString("N2", CultureInfo.InvariantCulture)}",
                "€ EUR" => $"€{amount.ToString("N2", CultureInfo.GetCultureInfo("de-DE"))}",
                _ => amount.ToString("C2")
            };
        }

        public static ThemePalette GetThemePalette(string theme)
        {
            return theme switch
            {
                "Slate Light" => new ThemePalette(
                    MainBg: Color.FromArgb(241, 245, 249),
                    SidebarBg: Color.FromArgb(255, 255, 255),
                    CardBg: Color.FromArgb(255, 255, 255),
                    InputBg: Color.FromArgb(248, 250, 252),
                    AltRowBg: Color.FromArgb(241, 245, 249),
                    BorderColor: Color.FromArgb(203, 213, 225),
                    TextPrimary: Color.FromArgb(15, 23, 42),
                    TextMuted: Color.FromArgb(71, 85, 105),
                    Accent: Color.FromArgb(79, 70, 229),
                    IsDark: false),

                "Emerald Night" => new ThemePalette(
                    MainBg: Color.FromArgb(9, 20, 18),
                    SidebarBg: Color.FromArgb(13, 29, 26),
                    CardBg: Color.FromArgb(16, 36, 32),
                    InputBg: Color.FromArgb(23, 49, 44),
                    AltRowBg: Color.FromArgb(20, 43, 38),
                    BorderColor: Color.FromArgb(34, 77, 68),
                    TextPrimary: Color.FromArgb(236, 253, 245),
                    TextMuted: Color.FromArgb(134, 239, 172),
                    Accent: Color.FromArgb(16, 185, 129),
                    IsDark: true),

                "Nordic Frost" => new ThemePalette(
                    MainBg: Color.FromArgb(236, 240, 245),
                    SidebarBg: Color.FromArgb(248, 250, 252),
                    CardBg: Color.FromArgb(255, 255, 255),
                    InputBg: Color.FromArgb(241, 245, 249),
                    AltRowBg: Color.FromArgb(248, 250, 252),
                    BorderColor: Color.FromArgb(186, 200, 216),
                    TextPrimary: Color.FromArgb(30, 41, 59),
                    TextMuted: Color.FromArgb(71, 85, 105),
                    Accent: Color.FromArgb(2, 132, 199),
                    IsDark: false),

                _ => new ThemePalette(
                    MainBg: Color.FromArgb(11, 15, 25),
                    SidebarBg: Color.FromArgb(15, 23, 42),
                    CardBg: Color.FromArgb(18, 25, 39),
                    InputBg: Color.FromArgb(30, 41, 59),
                    AltRowBg: Color.FromArgb(22, 30, 46),
                    BorderColor: Color.FromArgb(51, 65, 85),
                    TextPrimary: Color.FromArgb(248, 250, 252),
                    TextMuted: Color.FromArgb(148, 163, 184),
                    Accent: Color.FromArgb(99, 102, 241),
                    IsDark: true)
            };
        }

        private static string GetDatabaseFilePath()
        {
            var builder = new SqliteConnectionStringBuilder(DatabaseInitializer.ConnectionString);
            return Path.IsPathRooted(builder.DataSource)
                ? builder.DataSource
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, builder.DataSource);
        }

        public class AppPreferences
        {
            public string Language { get; set; } = "English";
            public string Theme { get; set; } = "Midnight Dark";
            public string Currency { get; set; } = "₺ TRY";
            public int DefaultLowStockLevel { get; set; } = 5;
        }

        public record ThemePalette(
            Color MainBg,
            Color SidebarBg,
            Color CardBg,
            Color InputBg,
            Color AltRowBg,
            Color BorderColor,
            Color TextPrimary,
            Color TextMuted,
            Color Accent,
            bool IsDark);

        public static class AppLocalization
        {
            public static string CurrentLanguage => LoadPreferences().Language;

            public static string T(string key)
            {
                string lang = CurrentLanguage;

                return (lang, key) switch
                {
                    // Navigation & Titles
                    ("العربية", "Dashboard") => "الرئيسية",
                    ("Türkçe", "Dashboard") => "Panel",
                    ("Español", "Dashboard") => "Panel",
                    ("Français", "Dashboard") => "Tableau de bord",

                    ("العربية", "Products") => "المنتجات",
                    ("Türkçe", "Products") => "Ürünler",
                    ("Español", "Products") => "Productos",
                    ("Français", "Products") => "Produits",

                    ("العربية", "Inventory") => "المخزون",
                    ("Türkçe", "Inventory") => "Envanter",
                    ("Español", "Inventory") => "Inventario",
                    ("Français", "Inventory") => "Inventaire",

                    ("العربية", "Sales") => "المبيعات",
                    ("Türkçe", "Sales") => "Satışlar",
                    ("Español", "Sales") => "Ventas",
                    ("Français", "Sales") => "Ventes",

                    ("العربية", "Purchases") => "المشتريات",
                    ("Türkçe", "Purchases") => "Alışlar",
                    ("Español", "Purchases") => "Compras",
                    ("Français", "Purchases") => "Achats",

                    ("العربية", "Reports") => "التقارير",
                    ("Türkçe", "Reports") => "Raporlar",
                    ("Español", "Reports") => "Reportes",
                    ("Français", "Reports") => "Rapports",

                    ("العربية", "Settings") => "الإعدادات",
                    ("Türkçe", "Settings") => "Ayarlar",
                    ("Español", "Settings") => "Ajustes",
                    ("Français", "Settings") => "Paramètres",

                    // Dashboard
                    ("العربية", "Total Products") => "إجمالي المنتجات",
                    ("Türkçe", "Total Products") => "Toplam Ürün",
                    ("Español", "Total Products") => "Total de Productos",
                    ("Français", "Total Products") => "Total Produits",

                    ("العربية", "Stock Quantity") => "كمية المخزون",
                    ("Türkçe", "Stock Quantity") => "Stok Miktarı",
                    ("Español", "Stock Quantity") => "Cantidad en Stock",
                    ("Français", "Stock Quantity") => "Quantité en Stock",

                    ("العربية", "Low Stock") => "مخزون منخفض",
                    ("Türkçe", "Low Stock") => "Düşük Stok",
                    ("Español", "Low Stock") => "Stock Bajo",
                    ("Français", "Low Stock") => "Stock Faible",

                    ("العربية", "Total Sales") => "إجمالي المبيعات",
                    ("Türkçe", "Total Sales") => "Toplam Satış",
                    ("Español", "Total Sales") => "Ventas Totales",
                    ("Français", "Total Sales") => "Ventes Totales",

                    ("العربية", "Recent Activity") => "النشاط الأخير",
                    ("Türkçe", "Recent Activity") => "Son İşlemler",
                    ("Español", "Recent Activity") => "Actividad Reciente",
                    ("Français", "Recent Activity") => "Activité Récente",

                    ("العربية", "Inventory Overview") => "نظرة عامة على المخزون",
                    ("Türkçe", "Inventory Overview") => "Envanter Özeti",
                    ("Español", "Inventory Overview") => "Resumen de Inventario",
                    ("Français", "Inventory Overview") => "Aperçu de l'Inventaire",

                    // Products
                    ("العربية", "Manage Products") => "إدارة المنتجات",
                    ("Türkçe", "Manage Products") => "Ürün Yönetimi",
                    ("Español", "Manage Products") => "Gestionar Productos",
                    ("Français", "Manage Products") => "Gérer les Produits",

                    ("العربية", "Stored Products") => "المنتجات المخزنة",
                    ("Türkçe", "Stored Products") => "Kayıtlı Ürünler",
                    ("Español", "Stored Products") => "Productos Almacenados",
                    ("Français", "Stored Products") => "Produits Enregistrés",

                    ("العربية", "+ Add") => "+ إضافة",
                    ("Türkçe", "+ Add") => "+ Ekle",
                    ("Español", "+ Add") => "+ Agregar",
                    ("Français", "+ Add") => "+ Ajouter",

                    ("العربية", "Update") => "تحديث",
                    ("Türkçe", "Update") => "Güncelle",
                    ("Español", "Update") => "Actualizar",
                    ("Français", "Update") => "Mettre à jour",

                    ("العربية", "Delete") => "حذف",
                    ("Türkçe", "Delete") => "Sil",
                    ("Español", "Delete") => "Eliminar",
                    ("Français", "Delete") => "Supprimer",

                    ("العربية", "Clear") => "مسح",
                    ("Türkçe", "Clear") => "Temizle",
                    ("Español", "Clear") => "Limpiar",
                    ("Français", "Clear") => "Effacer",

                    // Inventory
                    ("العربية", "Inventory Stock Control") => "التحكم بمخزون الجرد",
                    ("Türkçe", "Inventory Stock Control") => "Envanter Stok Kontrolü",
                    ("Español", "Inventory Stock Control") => "Control de Stock de Inventario",
                    ("Français", "Inventory Stock Control") => "Contrôle du Stock d'Inventaire",

                    ("العربية", "Stock Levels") => "مستويات المخزون",
                    ("Türkçe", "Stock Levels") => "Stok Seviyeleri",
                    ("Español", "Stock Levels") => "Niveles de Stock",
                    ("Français", "Stock Levels") => "Niveaux de Stock",

                    ("العربية", "+ Add Stock") => "+ زيادة مخزون",
                    ("Türkçe", "+ Add Stock") => "+ Stok Ekle",
                    ("Español", "+ Add Stock") => "+ Añadir Stock",
                    ("Français", "+ Add Stock") => "+ Ajouter Stock",

                    ("العربية", "- Remove") => "- خصم",
                    ("Türkçe", "- Remove") => "- Düş",
                    ("Español", "- Remove") => "- Quitar",
                    ("Français", "- Remove") => "- Retirer",

                    // Sales
                    ("العربية", "New Sale") => "عملية بيع جديدة",
                    ("Türkçe", "New Sale") => "Yeni Satış",
                    ("Español", "New Sale") => "Nueva Venta",
                    ("Français", "New Sale") => "Nouvelle Vente",

                    ("العربية", "Sales History") => "سجل المبيعات",
                    ("Türkçe", "Sales History") => "Satış Geçmişi",
                    ("Español", "Sales History") => "Historial de Ventas",
                    ("Français", "Sales History") => "Historique des Ventes",

                    ("العربية", "Complete Sale") => "إتمام البيع",
                    ("Türkçe", "Complete Sale") => "Satışı Tamamla",
                    ("Español", "Complete Sale") => "Completar Venta",
                    ("Français", "Complete Sale") => "Valider la Vente",

                    ("العربية", "Cancel Sale") => "إلغاء البيع",
                    ("Türkçe", "Cancel Sale") => "Satışı İptal Et",
                    ("Español", "Cancel Sale") => "Cancelar Venta",
                    ("Français", "Cancel Sale") => "Annuler la Vente",

                    // Purchases
                    ("العربية", "New Purchase") => "فاتورة شراء جديدة",
                    ("Türkçe", "New Purchase") => "Yeni Alış",
                    ("Español", "New Purchase") => "Nueva Compra",
                    ("Français", "New Purchase") => "Nouvel Achat",

                    ("العربية", "Purchases History") => "سجل المشتريات",
                    ("Türkçe", "Purchases History") => "Alış Geçmişi",
                    ("Español", "Purchases History") => "Historial de Compras",
                    ("Français", "Purchases History") => "Historique des Achats",

                    ("العربية", "+ Add Purchase") => "+ إضافة شراء",
                    ("Türkçe", "+ Add Purchase") => "+ Alış Ekle",
                    ("Español", "+ Add Purchase") => "+ Agregar Compra",
                    ("Français", "+ Add Purchase") => "+ Ajouter Achat",

                    ("العربية", "Cancel Purchase") => "إلغاء الشراء",
                    ("Türkçe", "Cancel Purchase") => "Alışı İptal Et",
                    ("Español", "Cancel Purchase") => "Cancelar Compra",
                    ("Français", "Cancel Purchase") => "Annuler l'Achat",

                    // Reports & Common
                    ("العربية", "Total Purchases") => "إجمالي المشتريات",
                    ("Türkçe", "Total Purchases") => "Toplam Alış",
                    ("Español", "Total Purchases") => "Compras Totales",
                    ("Français", "Total Purchases") => "Achats Totaux",

                    ("العربية", "Net (Sales - Purchases)") => "الصافي (مبيعات - مشتريات)",
                    ("Türkçe", "Net (Sales - Purchases)") => "Net (Satış - Alış)",
                    ("Español", "Net (Sales - Purchases)") => "Neto (Ventas - Compras)",
                    ("Français", "Net (Sales - Purchases)") => "Net (Ventes - Achats)",

                    ("العربية", "Inventory Value") => "قيمة المخزون",
                    ("Türkçe", "Inventory Value") => "Envanter Değeri",
                    ("Español", "Inventory Value") => "Valor de Inventario",
                    ("Français", "Inventory Value") => "Valeur du Stock",

                    ("العربية", "Export CSV") => "تصدير CSV",
                    ("Türkçe", "Export CSV") => "CSV Dışa Aktar",
                    ("Español", "Export CSV") => "Exportar CSV",
                    ("Français", "Export CSV") => "Exporter CSV",

                    ("العربية", "In Stock") => "متوفر",
                    ("Türkçe", "In Stock") => "Stokta",
                    ("Español", "In Stock") => "En Stock",
                    ("Français", "In Stock") => "En Stock",

                    ("العربية", "Out of Stock") => "نفذت الكمية",
                    ("Türkçe", "Out of Stock") => "Stokta Yok",
                    ("Español", "Out of Stock") => "Agotado",
                    ("Français", "Out of Stock") => "Rupture de Stock",

                    // Common Grid Headers
                    ("العربية", "Product") => "المنتج",
                    ("Türkçe", "Product") => "Ürün",
                    ("Español", "Product") => "Producto",
                    ("Français", "Product") => "Produit",

                    ("العربية", "Quantity") => "الكمية",
                    ("Türkçe", "Quantity") => "Miktar",
                    ("Español", "Quantity") => "Cantidad",
                    ("Français", "Quantity") => "Quantité",

                    ("العربية", "Unit Price") => "سعر الوحدة",
                    ("Türkçe", "Unit Price") => "Birim Fiyat",
                    ("Español", "Unit Price") => "Precio Unit.",
                    ("Français", "Unit Price") => "Prix Unit.",

                    ("العربية", "Unit Cost") => "تكلفة الوحدة",
                    ("Türkçe", "Unit Cost") => "Birim Maliyet",
                    ("Español", "Unit Cost") => "Costo Unit.",
                    ("Français", "Unit Cost") => "Coût Unit.",

                    ("العربية", "Total") => "الإجمالي",
                    ("Türkçe", "Total") => "Toplam",
                    ("Español", "Total") => "Total",
                    ("Français", "Total") => "Total",

                    ("العربية", "Date") => "التاريخ",
                    ("Türkçe", "Date") => "Tarih",
                    ("Español", "Date") => "Fecha",
                    ("Français", "Date") => "Date",

                    _ => key
                };
            }
        }
    }
}