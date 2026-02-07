using E_commerce_managment_Sys.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace E_commerce_managment_Sys.Views
{
    public partial class UserCart : Window
    {
        #region Fields
        private readonly E_Commerce_man _context;
        private readonly int _currentUserId;
        private readonly string _currentUsername;
        #endregion

        #region Constructor
        // Default constructor for XAML designer
        public UserCart()
        {
            InitializeComponent();
            _context = new E_Commerce_man();
            _currentUserId = 1; // Default user ID
            _currentUsername = "Guest";

            txtUserName.Text = _currentUsername;
            InitializeCart();
        }

        // Constructor with parameters
        public UserCart(int userId, string username)
        {
            InitializeComponent();
            _context = new E_Commerce_man();
            _currentUserId = userId;
            _currentUsername = username;

            txtUserName.Text = username;
            InitializeCart();
        }
        #endregion

        #region Initialization
        private void InitializeCart()
        {
            // Attach event handler for DataGrid row loading
            dgCart.LoadingRow += DataGrid_LoadingRow;
            LoadCart();
        }
        #endregion

        #region Load Data
        private void LoadCart()
        {
            try
            {
                // Get cart items for THIS USER ONLY
                var cartItems = _context.Cart
                    .Include(c => c.Product)
                    .Where(c => c.UserId == _currentUserId)
                    .Select(c => new CartViewModel
                    {
                        CartId = c.CartID,
                        ProductId = c.ProductId,
                        ProductName = c.Product.Name,
                        Price = c.Product.Price,
                        Quantity = c.Quantity,
                        Total = c.Product.Price * c.Quantity,
                        AvailableQuantity = c.Product.Quantity
                    })
                    .ToList();

                dgCart.ItemsSource = cartItems;
                UpdateSummary(cartItems);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading cart: {ex.Message}");
            }
        }

        private void UpdateSummary(List<CartViewModel> cartItems)
        {
            int totalItems = cartItems.Sum(c => c.Quantity);
            decimal grandTotal = cartItems.Sum(c => c.Total);

            txtTotalItems.Text = $"Total Items: {totalItems}";
            txtGrandTotal.Text = grandTotal.ToString("C");
        }
        #endregion

        #region DataGrid Events
        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is CartViewModel cartItem)
            {
                e.Row.Loaded += (s, args) => AttachButtonEvents(e.Row, cartItem);
            }
        }

        private void AttachButtonEvents(DataGridRow row, CartViewModel cartItem)
        {
            var increaseButton = FindVisualChild<Button>(row, "btnIncrease");
            var decreaseButton = FindVisualChild<Button>(row, "btnDecrease");
            var removeButton = FindVisualChild<Button>(row, "btnRemove");

            if (increaseButton != null)
            {
                increaseButton.Click -= BtnIncrease_Click;
                increaseButton.Click += BtnIncrease_Click;
                increaseButton.Tag = cartItem.CartId;
            }

            if (decreaseButton != null)
            {
                decreaseButton.Click -= BtnDecrease_Click;
                decreaseButton.Click += BtnDecrease_Click;
                decreaseButton.Tag = cartItem.CartId;
            }

            if (removeButton != null)
            {
                removeButton.Click -= BtnRemove_Click;
                removeButton.Click += BtnRemove_Click;
                removeButton.Tag = cartItem.CartId;
            }
        }
        #endregion

        #region Button Click Events
        private void BtnIncrease_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartId)
            {
                UpdateCartQuantity(cartId, 1);
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartId)
            {
                UpdateCartQuantity(cartId, -1);
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartId)
            {
                RemoveFromCart(cartId);
            }
        }

        private void BtnClearCart_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear your cart? All items will be returned to inventory.",
                "Confirm Clear Cart",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                ClearCart();
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            var cartItems = dgCart.ItemsSource as List<CartViewModel>;

            if (cartItems == null || !cartItems.Any())
            {
                ShowWarningMessage("Your cart is empty!");
                return;
            }

            var result = MessageBox.Show(
                $"Total Amount: {txtGrandTotal.Text}\n\nProceed with checkout?",
                "Confirm Checkout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                ProcessCheckout();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Cart Operations
        private void UpdateCartQuantity(int cartId, int change)
        {
            try
            {
                var cartItem = _context.Cart
                    .Include(c => c.Product)
                    .FirstOrDefault(c => c.CartID == cartId && c.UserId == _currentUserId);

                if (cartItem == null)
                {
                    ShowWarningMessage("Cart item not found!");
                    return;
                }

                int newQuantity = cartItem.Quantity + change;

                // If decreasing to 0, remove the item
                if (newQuantity <= 0)
                {
                    RemoveFromCart(cartId);
                    return;
                }

                // Check if we have enough product quantity when increasing
                if (change > 0)
                {
                    if (cartItem.Product.Quantity < 1)
                    {
                        ShowWarningMessage($"Not enough stock available for {cartItem.Product.Name}!");
                        return;
                    }

                    // Decrease product quantity
                    cartItem.Product.Quantity--;
                }
                else // Increasing back when decreasing cart
                {
                    // Increase product quantity
                    cartItem.Product.Quantity++;
                }

                cartItem.Quantity = newQuantity;
                _context.SaveChanges();

                LoadCart();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating cart: {ex.Message}");
            }
        }

        private void RemoveFromCart(int cartId)
        {
            try
            {
                var cartItem = _context.Cart
                    .Include(c => c.Product)
                    .FirstOrDefault(c => c.CartID == cartId && c.UserId == _currentUserId);

                if (cartItem == null)
                {
                    ShowWarningMessage("Cart item not found!");
                    return;
                }

                var result = MessageBox.Show(
                    $"Remove '{cartItem.Product.Name}' from cart?",
                    "Confirm Remove",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Return quantity to product
                    cartItem.Product.Quantity += cartItem.Quantity;

                    // Remove from cart
                    _context.Cart.Remove(cartItem);
                    _context.SaveChanges();

                    LoadCart();
                    ShowSuccessMessage("Item removed from cart!");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error removing item: {ex.Message}");
            }
        }

        private void ClearCart()
        {
            try
            {
                // Get cart items for THIS USER ONLY
                var cartItems = _context.Cart
                    .Include(c => c.Product)
                    .Where(c => c.UserId == _currentUserId)
                    .ToList();

                if (!cartItems.Any())
                {
                    ShowWarningMessage("Your cart is already empty!");
                    return;
                }

                // Return all quantities to products
                foreach (var item in cartItems)
                {
                    item.Product.Quantity += item.Quantity;
                }

                // Remove all cart items for THIS USER
                _context.Cart.RemoveRange(cartItems);
                _context.SaveChanges();

                LoadCart();
                ShowSuccessMessage("Cart cleared successfully!");
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error clearing cart: {ex.Message}");
            }
        }

        private void ProcessCheckout()
        {
            try
            {
                // Get cart items for THIS USER ONLY
                var cartItems = _context.Cart
                    .Where(c => c.UserId == _currentUserId)
                    .ToList();

                if (!cartItems.Any())
                {
                    ShowWarningMessage("Cart is empty!");
                    return;
                }

                // Remove all cart items for THIS USER (products quantities already decreased)
                _context.Cart.RemoveRange(cartItems);
                _context.SaveChanges();

                ShowSuccessMessage($"Order completed successfully!\n\nThank you for your purchase, {_currentUsername}!");
                LoadCart();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error processing checkout: {ex.Message}");
            }
        }
        #endregion

        #region UI Helpers
        private T FindVisualChild<T>(DependencyObject parent, string name) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T targetChild && (child as FrameworkElement)?.Name == name)
                {
                    return targetChild;
                }

                var result = FindVisualChild<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }
        #endregion

        #region Message Helpers
        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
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
