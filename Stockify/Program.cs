using System;
using System.Windows.Forms;
using Stockify.Data;
using Stockify.Forms;

namespace Stockify
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{e.Exception.Message}",
                    "Stockify",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    MessageBox.Show(
                        $"A fatal error occurred:\n{ex.Message}",
                        "Stockify",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize database:\n{ex.Message}",
                    "Stockify",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new DashboardForm());
        }
    }
}
