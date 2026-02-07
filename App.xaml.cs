using System;
using System.Windows;
using E_commerce_managment_Sys.Views;
using E_commerce_managment_Sys.Model;
using System.Linq;

namespace E_commerce_managment_Sys
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Initialize database and check connection
                using (var context = new E_Commerce_man())
                {
                    // Test database connection
                    var canConnect = context.Database.CanConnect();

                    if (!canConnect)
                    {
                        MessageBox.Show(
                            "Cannot connect to database!\n\nPlease check:\n" +
                            "1. SQL Server is running\n" +
                            "2. Connection string is correct\n" +
                            "3. Database exists",
                            "Database Connection Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        Shutdown();
                        return;
                    }

                    // Check if any users exist
                    var userExists = context.Users.Any();

                    if (!userExists)
                    {
                        MessageBox.Show(
                            "No users found in database!\n\n" +
                            "Please run the SQL script to insert sample data:\n" +
                            "- Admin: Ahmed / 123\n" +
                            "- Customer: Mido / 123",
                            "First Run - No Users",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }

                // Open Login Window (Main Entry Point)
                var loginWindow = new MainWindow();
                loginWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error starting application:\n\n{ex.Message}\n\n" +
                    $"Inner Exception:\n{ex.InnerException?.Message}",
                    "Startup Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}