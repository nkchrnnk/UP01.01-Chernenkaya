using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ObuvStore.Models;

namespace ObuvStore.Views
{
    public partial class ProductEditWindow : Window
    {
        public static bool IsOpen = false;

        private ProductsWindow mainWin;
        private ProductItem currentItem;
        private string newPhoto = "";

        public ProductEditWindow(ProductsWindow parent, ProductItem item)
        {
            InitializeComponent();
            IsOpen = true;
            mainWin = parent;
            currentItem = item;

            using (var db = new ObuvDB_ChernenkayaEntities2())
            {
                CategoryBox.ItemsSource = db.Categories.ToList();
                ManufacturerBox.ItemsSource = db.Manufacturers.ToList();
                SupplierBox.ItemsSource = db.Suppliers.ToList();
                UnitBox.ItemsSource = db.Units.ToList();
            }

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
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Фото|*.png;*.jpg;*.jpeg" };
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
                string photoPath = isEdit ? currentItem.PhotoPath : "";

                if (newPhoto != "")
                {
                    if (isEdit && !string.IsNullOrEmpty(photoPath))
                    {
                        string oldFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath);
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

                    photoPath = Path.Combine("ProductImages", fileName);
                }

                using (var db = new ObuvDB_ChernenkayaEntities2())
                {
                    Products entity;
                    if (isEdit)
                    {
                        entity = db.Products.Find(currentItem.Id);
                    }
                    else
                    {
                        entity = new Products { Article = "ART-" + DateTime.Now.ToString("HHmmssff") };
                        db.Products.Add(entity);
                    }

                    entity.Name = NameTextBox.Text.Trim();
                    entity.CategoryId = (int)CategoryBox.SelectedValue;
                    entity.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim();
                    entity.ManufacturerId = (int)ManufacturerBox.SelectedValue;
                    entity.SupplierId = (int)SupplierBox.SelectedValue;
                    entity.UnitId = (int)UnitBox.SelectedValue;
                    entity.Price = price;
                    entity.DiscountPercent = (byte)discount;
                    entity.PhotoPath = string.IsNullOrWhiteSpace(photoPath) ? null : photoPath;

                    db.SaveChanges();

                    var oldStocks = db.ProductStocks.Where(ps => ps.ProductId == entity.Id).ToList();
                    db.ProductStocks.RemoveRange(oldStocks);

                    var firstSize = db.Sizes.First();
                    db.ProductStocks.Add(new ProductStocks
                    {
                        ProductId = entity.Id,
                        SizeId = firstSize.Id,
                        StockQuantity = stock
                    });
                    db.SaveChanges();
                }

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
