using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ObuvStore.Models;
using ObuvStore.Services;

namespace ObuvStore.Views
{
    public partial class ProductEditWindow : Window
    {
        public static bool IsOpen = false;

        private DatabaseService db = new DatabaseService();
        private ProductsWindow mainWin;
        private ProductItem currentItem;
        private string newPhoto = "";

        public ProductEditWindow(ProductsWindow parent, ProductItem item)
        {
            InitializeComponent();
            IsOpen = true;
            mainWin = parent;
            currentItem = item;

            CategoryBox.ItemsSource = db.GetTable("Categories").DefaultView;
            ManufacturerBox.ItemsSource = db.GetTable("Manufacturers").DefaultView;
            SupplierBox.ItemsSource = db.GetTable("Suppliers").DefaultView;
            UnitBox.ItemsSource = db.GetTable("Units").DefaultView;

            if (currentItem != null)
            {
                Title = "Редактирование товара";
                TitleTextBlock.Text = "Редактирование товара";
                IdPanel.Visibility = Visibility.Visible;

                IdTextBox.Text = currentItem.Id.ToString();
                NameTextBox.Text = currentItem.ProductName;
                CategoryBox.SelectedValue = currentItem.CategoryId;
                DescriptionTextBox.Text = currentItem.Description;
                ManufacturerBox.SelectedValue = currentItem.ManufacturerId;
                SupplierBox.SelectedValue = currentItem.SupplierId;
                UnitBox.SelectedValue = currentItem.UnitId;
                PriceTextBox.Text = currentItem.Price.ToString();
                StockTextBox.Text = currentItem.StockQuantity.ToString();
                DiscountTextBox.Text = currentItem.DiscountPercent.ToString();
                PhotoPreview.Source = new BitmapImage(new Uri(currentItem.DisplayImagePath, UriKind.RelativeOrAbsolute));
            }
            else
            {
                Title = "Добавление товара";
                TitleTextBlock.Text = "Добавление товара";
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            IsOpen = false;
            base.OnClosed(e);
        }

        private void SelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Фото|*.png;*.jpg;*.jpeg";
            if (dlg.ShowDialog() == true)
            {
                newPhoto = dlg.FileName;
                PhotoPreview.Source = new BitmapImage(new Uri(newPhoto));
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (NameTextBox.Text == "" || CategoryBox.SelectedValue == null ||
                ManufacturerBox.SelectedValue == null || SupplierBox.SelectedValue == null || UnitBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text.Replace('.', ','), out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть больше или равна 0!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockTextBox.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Количество не может быть меньше 0!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(DiscountTextBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isEdit = currentItem != null;
                ProductItem p = isEdit ? currentItem : new ProductItem();

                if (newPhoto != "")
                {
                    if (isEdit && !string.IsNullOrEmpty(p.PhotoPath))
                    {
                        string oldFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, p.PhotoPath);
                        if (File.Exists(oldFile)) File.Delete(oldFile);
                    }

                    string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
                    Directory.CreateDirectory(folder);
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".png";
                    string fullPath = Path.Combine(folder, fileName);

                    BitmapImage bmp = new BitmapImage(new Uri(newPhoto));
                    TransformedBitmap resized = new TransformedBitmap(bmp, new ScaleTransform(300.0 / bmp.PixelWidth, 200.0 / bmp.PixelHeight));
                    PngBitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(resized));
                    using (FileStream fs = new FileStream(fullPath, FileMode.Create))
                    {
                        encoder.Save(fs);
                    }

                    p.PhotoPath = Path.Combine("ProductImages", fileName);
                }

                p.ProductName = NameTextBox.Text.Trim();
                p.CategoryId = (int)CategoryBox.SelectedValue;
                p.Description = DescriptionTextBox.Text.Trim();
                p.ManufacturerId = (int)ManufacturerBox.SelectedValue;
                p.SupplierId = (int)SupplierBox.SelectedValue;
                p.UnitId = (int)UnitBox.SelectedValue;
                p.Price = price;
                p.StockQuantity = stock;
                p.DiscountPercent = discount;

                db.SaveProduct(p, isEdit);
                MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                mainWin.RefreshProducts();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
