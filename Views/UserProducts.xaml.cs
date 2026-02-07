using E_commerce_managment_Sys.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace E_commerce_managment_Sys.Views
{
    public partial class UserProducts : Window
    {
        #region Fields
        private readonly E_Commerce_man _context;
        private readonly int _currentUserId;
        private readonly string _currentUsername;
        private List<ProductViewModel> _productsList;
        #endregion

        #region Constructor
        // Default constructor for XAML designer
        public UserProducts()
        {
            InitializeComponent();
            _context = new E_Commerce_man();
            _currentUserId = 1; // Default user ID
            _currentUsername = "Guest";

            txtUserName.Text = _currentUsername;

            LoadProducts();
            UpdateCartCount();
        }

        // Constructor with parameters
        public UserProducts(int userId, string username)
        {
            InitializeComponent();
            _context = new E_Commerce_man();
            _currentUserId = userId;
            _currentUsername = username;

            txtUserName.Text = username;

            LoadProducts();
            UpdateCartCount();
        }
        #endregion

        #region Load Data
        private void LoadProducts()
        {
            try
            {
                var products = _context.Products
                    .Where(p => p != null)
                    .OrderBy(p => p.Id)
                    .ToList();

                _productsList = products.Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name ?? "Unknown",
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Category = p.Category ?? "N/A",
                    Description = p.Description ?? "",
                    IsAvailable = p.Quantity > 0
                }).ToList();

                lvProducts.ItemsSource = _productsList;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading products: {ex.Message}\n\nDetails: {ex.InnerException?.Message}");
            }
        }

        private void UpdateCartCount()
        {
            try
            {
                // Get cart count for CURRENT USER ONLY
                var cartCount = _context.Cart
                    .Where(c => c.UserId == _currentUserId)
                    .Sum(c => (int?)c.Quantity) ?? 0;

                txtCartCount.Text = cartCount.ToString();
            }
            catch (Exception ex)
            {
                txtCartCount.Text = "0";
            }
        }
        #endregion

        #region Button Click Events
        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is int productId)
                {
                    AddProductToCart(productId);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding to cart: {ex.Message}");
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
            UpdateCartCount();
            ShowStatusMessage("✓ Products refreshed successfully!");
        }

        private void BtnViewCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var cartWindow = new UserCart(_currentUserId, _currentUsername);
                cartWindow.ShowDialog();

                // Refresh after cart window closes
                LoadProducts();
                UpdateCartCount();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error opening cart: {ex.Message}");
            }
        }
        #endregion

        #region Cart Operations
        private void AddProductToCart(int productId)
        {
            try
            {
                // Get the product from database
                var product = _context.Products.Find(productId);

                if (product == null)
                {
                    ShowWarningMessage("Product not found!");
                    return;
                }

                if (product.Quantity <= 0)
                {
                    ShowWarningMessage("Product is out of stock!");
                    return;
                }

                // Check if product already exists in THIS USER'S cart
                var existingCartItem = _context.Cart
                    .FirstOrDefault(c => c.UserId == _currentUserId && c.ProductId == productId);

                if (existingCartItem != null)
                {
                    // Check if we have enough quantity
                    if (product.Quantity < 1)
                    {
                        ShowWarningMessage($"Cannot add more. Only {product.Quantity} items available!");
                        return;
                    }

                    // Increment quantity in cart
                    existingCartItem.Quantity++;
                }
                else
                {
                    // Add new item to THIS USER'S cart
                    var newCartItem = new Cart
                    {
                        UserId = _currentUserId,
                        ProductId = productId,
                        Quantity = 1
                    };
                    _context.Cart.Add(newCartItem);
                }

                // Decrease product quantity in database
                product.Quantity--;

                // Save changes
                _context.SaveChanges();

                // Update UI
                LoadProducts();
                UpdateCartCount();
                ShowStatusMessage($"✓ '{product.Name}' added to your cart!");
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding product to cart: {ex.Message}");
            }
        }
        #endregion

        #region Message Helpers
        private void ShowStatusMessage(string message)
        {
            txtStatus.Text = message;
            statusBorder.Visibility = Visibility.Visible;

            // Clear message after 3 seconds
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3)
            };
            timer.Tick += (s, e) =>
            {
                statusBorder.Visibility = Visibility.Collapsed;
                txtStatus.Text = "";
                timer.Stop();
            };
            timer.Start();
        }

        private void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        #endregion

        #region Cleanup
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context?.Dispose();
        }
        #endregion
    }

}
