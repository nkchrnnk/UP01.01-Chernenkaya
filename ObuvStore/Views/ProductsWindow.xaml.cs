using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ObuvStore.Models;

namespace ObuvStore.Views
{
    public partial class ProductsWindow : Window
    {
        private AppUser user;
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
                using (var db = new ObuvDB_ChernenkayaEntities2())
                {
                    allProducts = db.Products.Select(p => new ProductItem
                    {
                        Id = p.Id,
                        Article = p.Article,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Categories.Name,
                        ProductName = p.Name,
                        Description = p.Description ?? "",
                        ManufacturerId = p.ManufacturerId,
                        ManufacturerName = p.Manufacturers.Name,
                        SupplierId = p.SupplierId,
                        SupplierName = p.Suppliers.Name,
                        Price = p.Price,
                        UnitId = p.UnitId,
                        UnitName = p.Units.Name,
                        StockQuantity = p.ProductStocks.Sum(ps => (int?)ps.StockQuantity) ?? 0,
                        DiscountPercent = p.DiscountPercent,
                        PhotoPath = p.PhotoPath ?? ""
                    }).ToList();
                }

                if (FilterPanel.Visibility == Visibility.Visible)
                {
                    var suppliers = new List<string> { "Все поставщики" };
                    suppliers.AddRange(allProducts.Select(p => p.SupplierName).Distinct());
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

            string sup = SupplierFilterBox?.SelectedItem?.ToString() ?? "Все поставщики";
            string[] words = (SearchBox?.Text ?? "").ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            var result = allProducts.Where(p =>
            {
                if (sup != "Все поставщики" && p.SupplierName != sup) return false;
                string text = (p.Article + " " + p.ProductName + " " + p.CategoryName + " " + p.Description + " " + p.ManufacturerName + " " + p.SupplierName + " " + p.UnitName).ToLower();
                return words.All(w => text.Contains(w));
            }).ToList();

            if (SortBox != null && SortBox.SelectedIndex == 1)
                result = result.OrderBy(p => p.StockQuantity).ToList();
            else if (SortBox != null && SortBox.SelectedIndex == 2)
                result = result.OrderByDescending(p => p.StockQuantity).ToList();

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
            var item = ProductsListView.SelectedItem as ProductItem;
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

            using (var db = new ObuvDB_ChernenkayaEntities2())
            {
                if (db.OrderItems.Any(oi => oi.ProductId == selectedProduct.Id))
                {
                    MessageBox.Show("Товар есть в заказе, удалить нельзя!", "Запрещено", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (MessageBox.Show("Удалить товар навсегда?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    var prod = db.Products.Find(selectedProduct.Id);
                    if (prod != null)
                    {
                        db.Products.Remove(prod);
                        db.SaveChanges();
                    }

                    if (!string.IsNullOrEmpty(selectedProduct.PhotoPath))
                    {
                        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, selectedProduct.PhotoPath);
                        if (File.Exists(path)) File.Delete(path);
                    }
                    selectedProduct = null;
                    RefreshProducts();
                }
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
