using E_commerce_managment_Sys.Model;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using E_commerce_managment_Sys.Views;

namespace E_commerce_managment_Sys
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new E_Commerce_man();

                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password.Trim();

                var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user == null)
                {
                    MessageBox.Show("❌ Invalid username or password", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show($"✅ Welcome, {user.Username}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                if (user.Role == "Admin")
                {
                    var adminWindow = new Dashboard();
                    adminWindow.Show();
                }
                else
                {
                    var userWindow = new UserProducts();
                    userWindow.Show();
                }

                this.Close();
            }catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }

        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}