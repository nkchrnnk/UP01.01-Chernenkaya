using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using ObuvStore.Models;
using ObuvStore.Services;

namespace ObuvStore.Views
{
    public partial class ProductsWindow : Window
    {
        private AppUser user;
        private DatabaseService db = new DatabaseService();
        private List<ProductItem> allProducts = new List<ProductItem>();
        private ProductItem selectedProduct;

        public ProductsWindow(AppUser currentUser)
        {
            InitializeComponent();
            user = currentUser;

            UserFullNameTextBlock.Text = user.FullName;
            Title = "Список товаров — " + user.RoleName;
            HeaderTitleTextBlock.Text = "Список товаров (" + user.RoleName + ")";

            if (user.RoleName == "Менеджер" || user.RoleName == "Администратор")
            {
                FilterPanel.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;
            }

            if (user.RoleName == "Администратор")
            {
                AdminPanel.Visibility = Visibility.Visible;
            }

            RefreshProducts();
        }

        public void RefreshProducts()
        {
            try
            {
                allProducts = db.GetAllProducts();

                if (FilterPanel.Visibility == Visibility.Visible)
                {
                    List<string> suppliers = new List<string> { "Все поставщики" };
                    for (int i = 0; i < allProducts.Count; i++)
                    {
                        if (!suppliers.Contains(allProducts[i].SupplierName))
                            suppliers.Add(allProducts[i].SupplierName);
                    }
                    SupplierFilterBox.ItemsSource = suppliers;
                    SupplierFilterBox.SelectedIndex = 0;
                }

                UpdateList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            UpdateList();
        }

        private void UpdateList()
        {
            if (allProducts == null || ProductsListView == null) return;

            List<ProductItem> result = new List<ProductItem>();
            string sup = SupplierFilterBox?.SelectedItem?.ToString() ?? "Все поставщики";
            string[] words = (SearchBox?.Text ?? "").ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < allProducts.Count; i++)
            {
                ProductItem p = allProducts[i];
                if (sup != "Все поставщики" && p.SupplierName != sup) continue;

                string text = (p.Article + " " + p.ProductName + " " + p.CategoryName + " " + p.Description + " " + p.ManufacturerName + " " + p.SupplierName + " " + p.UnitName).ToLower();
                bool ok = true;
                for (int j = 0; j < words.Length; j++)
                {
                    if (!text.Contains(words[j])) ok = false;
                }

                if (ok) result.Add(p);
            }

            if (SortBox != null && SortBox.SelectedIndex > 0)
            {
                for (int i = 0; i < result.Count - 1; i++)
                {
                    for (int j = 0; j < result.Count - 1 - i; j++)
                    {
                        bool swap = (SortBox.SelectedIndex == 1 && result[j].StockQuantity > result[j + 1].StockQuantity) ||
                                    (SortBox.SelectedIndex == 2 && result[j].StockQuantity < result[j + 1].StockQuantity);
                        if (swap)
                        {
                            ProductItem t = result[j];
                            result[j] = result[j + 1];
                            result[j + 1] = t;
                        }
                    }
                }
            }

            ProductsListView.ItemsSource = result;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductEditWindow.IsOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new ProductEditWindow(this, null).Show();
        }

        private void ProductsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProductItem item = ProductsListView.SelectedItem as ProductItem;
            if (item == null) return;
            selectedProduct = item;

            if (user.RoleName != "Администратор") return;

            if (ProductEditWindow.IsOpen)
            {
                MessageBox.Show("Нельзя открыть два окна редактирования!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new ProductEditWindow(this, item).Show();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Сначала выберите товар!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!db.CanDelete(selectedProduct.Id))
            {
                MessageBox.Show("Товар есть в заказе, удалить нельзя!", "Запрещено", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Удалить товар навсегда?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                db.DeleteProduct(selectedProduct.Id);
                if (!string.IsNullOrEmpty(selectedProduct.PhotoPath))
                {
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, selectedProduct.PhotoPath);
                    if (File.Exists(path)) File.Delete(path);
                }
                selectedProduct = null;
                RefreshProducts();
            }
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            new OrdersWindow(user).Show();
            Close();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
