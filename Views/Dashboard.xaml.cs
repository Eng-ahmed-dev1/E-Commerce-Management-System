using E_commerce_managment_Sys.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace E_commerce_managment_Sys.Views
{
    public partial class Dashboard : Window
    {
        #region Fields
        private ObservableCollection<Product> _products;
        private readonly E_Commerce_man _context;
        #endregion

        #region Constructor
        public Dashboard()
        {
            InitializeComponent();
            _context = new E_Commerce_man();
            InitializeDashboard();
        }
        #endregion

        #region Initialization
        private void InitializeDashboard()
        {
            dgProducts.LoadingRow += DataGrid_LoadingRow;
            LoadProducts();
        }
        #endregion

        #region Load Data
        private void LoadProducts()
        {
            try
            {
                var productList = _context.Products.OrderBy(p => p.Id).ToList();
                _products = new ObservableCollection<Product>(productList);
                dgProducts.ItemsSource = _products;
                UpdateProductCount();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading products: {ex.Message}");
            }
        }
        #endregion

        #region Button Click Events
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var newProduct = CreateProductFromInput();
                _context.Products.Add(newProduct);
                _context.SaveChanges();

                LoadProducts();
                ClearInputFields();
                ShowSuccessMessage("✅ Product added successfully!");
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding product: {ex.Message}\n\n{ex.InnerException?.Message}");
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!IsProductSelected())
            {
                ShowWarningMessage("⚠️ Please select a product to update!");
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                int productId = int.Parse(txtProductId.Text);
                var product = _context.Products.Find(productId);

                if (product != null)
                {
                    UpdateProductFromInput(product);
                    _context.SaveChanges();

                    LoadProducts();
                    ClearInputFields();
                    ShowSuccessMessage("✅ Product updated successfully!");
                }
                else
                {
                    ShowWarningMessage("⚠️ Product not found!");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating product: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            PerformSearch();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new MainWindow();
                loginWindow.Show();
                this.Close();
            }
        }
        #endregion

        #region Search
        private void PerformSearch()
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgProducts.ItemsSource = _products;
            }
            else
            {
                var filtered = _products.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Id.ToString().Contains(searchText) ||
                    p.Price.ToString().Contains(searchText) ||
                    (p.Category != null && p.Category.ToLower().Contains(searchText)) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText))
                ).ToList();

                dgProducts.ItemsSource = filtered;
            }

            UpdateProductCount();
        }
        #endregion

        #region DataGrid Events
        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Product product)
            {
                e.Row.Loaded += (s, args) => AttachButtonEvents(e.Row, product);
            }
        }

        private void AttachButtonEvents(DataGridRow row, Product product)
        {
            var editButton = FindVisualChild<Button>(row, "btnEdit");
            var deleteButton = FindVisualChild<Button>(row, "btnDelete");

            if (editButton != null)
            {
                editButton.Click -= EditButton_Click;
                editButton.Click += EditButton_Click;
                editButton.Tag = product;
            }

            if (deleteButton != null)
            {
                deleteButton.Click -= DeleteButton_Click;
                deleteButton.Click += DeleteButton_Click;
                deleteButton.Tag = product;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                LoadProductToForm(product);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                DeleteProduct(product);
            }
        }
        #endregion

        #region Product Operations
        private Product CreateProductFromInput()
        {
            return new Product
            {
                Name = txtProductName.Text.Trim(),
                Price = decimal.Parse(txtProductPrice.Text),
                Quantity = int.Parse(txtProductQuantity.Text),
                Category = (cmbProductCategory.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Description = txtProductDescription.Text.Trim()
            };
        }

        private void UpdateProductFromInput(Product product)
        {
            product.Name = txtProductName.Text.Trim();
            product.Price = decimal.Parse(txtProductPrice.Text);
            product.Quantity = int.Parse(txtProductQuantity.Text);
            product.Category = (cmbProductCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
            product.Description = txtProductDescription.Text.Trim();
        }

        private void LoadProductToForm(Product product)
        {
            txtProductId.Text = product.Id.ToString();
            txtProductName.Text = product.Name;
            txtProductPrice.Text = product.Price.ToString("F2");
            txtProductQuantity.Text = product.Quantity.ToString();
            txtProductDescription.Text = product.Description;

            // Set ComboBox selection
            if (!string.IsNullOrEmpty(product.Category))
            {
                foreach (ComboBoxItem item in cmbProductCategory.Items)
                {
                    if (item.Content.ToString() == product.Category)
                    {
                        cmbProductCategory.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void DeleteProduct(Product product)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{product.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var productToDelete = _context.Products.Find(product.Id);
                    if (productToDelete != null)
                    {
                        _context.Products.Remove(productToDelete);
                        _context.SaveChanges();

                        LoadProducts();
                        ShowSuccessMessage("✅ Product deleted successfully!");
                    }
                }
                catch (Exception ex)
                {
                    ShowErrorMessage($"Error deleting product: {ex.Message}");
                }
            }
        }
        #endregion

        #region Validation
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                ShowWarningMessage("⚠️ Please enter product name!");
                txtProductName.Focus();
                return false;
            }

            if (!ValidatePrice())
            {
                ShowWarningMessage("⚠️ Please enter a valid price greater than 0!");
                txtProductPrice.Focus();
                return false;
            }

            if (!ValidateQuantity())
            {
                ShowWarningMessage("⚠️ Please enter a valid quantity (0 or greater)!");
                txtProductQuantity.Focus();
                return false;
            }

            return true;
        }

        private bool ValidatePrice()
        {
            return !string.IsNullOrWhiteSpace(txtProductPrice.Text) &&
                   decimal.TryParse(txtProductPrice.Text, out decimal price) &&
                   price > 0;
        }

        private bool ValidateQuantity()
        {
            return !string.IsNullOrWhiteSpace(txtProductQuantity.Text) &&
                   int.TryParse(txtProductQuantity.Text, out int quantity) &&
                   quantity >= 0;
        }

        private bool IsProductSelected()
        {
            return !string.IsNullOrWhiteSpace(txtProductId.Text);
        }
        #endregion

        #region UI Helpers
        private void ClearInputFields()
        {
            txtProductId.Clear();
            txtProductName.Clear();
            txtProductPrice.Clear();
            txtProductQuantity.Clear();
            txtProductDescription.Clear();
            cmbProductCategory.SelectedIndex = -1;
            txtProductName.Focus();
        }

        private void UpdateProductCount()
        {
            int count = (dgProducts.ItemsSource as System.Collections.IEnumerable)?
                .Cast<object>()
                .Count() ?? 0;
            txtProductCount.Text = $"Count: {count}";
        }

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
