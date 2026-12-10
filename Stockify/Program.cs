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
            DatabaseInitializer.Initialize();
            Application.Run(new DashboardForm());
        }
    }
}