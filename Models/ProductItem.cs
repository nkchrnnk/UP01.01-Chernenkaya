using System;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace ObuvStore.Models
{
    public class ProductItem
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public int StockQuantity { get; set; }
        public int DiscountPercent { get; set; }
        public string PhotoPath { get; set; }

        public string DisplayImagePath
        {
            get
            {
                if (!string.IsNullOrEmpty(PhotoPath))
                {
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PhotoPath);
                    if (File.Exists(path)) return path;
                    return "pack://application:,,,/Resources/" + PhotoPath;
                }
                return "pack://application:,,,/Resources/picture.png";
            }
        }

        public Visibility OriginalPriceVisibility => DiscountPercent > 0 ? Visibility.Visible : Visibility.Collapsed;
        public string OriginalPriceText => Price.ToString("0.00") + " руб.";
        public string FinalPriceText => (Price - Price * DiscountPercent / 100).ToString("0.00") + " руб.";

        public Brush RowBackground
        {
            get
            {
                if (StockQuantity == 0) return Brushes.LightBlue;
                if (DiscountPercent > 15) return (SolidColorBrush)new BrushConverter().ConvertFrom("#2E8B57");
                return Brushes.White;
            }
        }
    }
}
