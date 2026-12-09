using System;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Create the database + tables + sample data automatically (first run only).
            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not connect to SQL Server.\n\n" +
                    "Server name used: " + DatabaseHelper.ServerName + "\n\n" +
                    "Open DatabaseHelper.cs and change ServerName to your SQL Server instance " +
                    "(see README.md, step 3).\n\nDetails: " + ex.Message,
                    "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // The FIRST form is always the Login form.
            Application.Run(new LoginForm());
        }
    }
}
