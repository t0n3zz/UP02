using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ToyStore.Models;

namespace ToyStore.Helpers
{
    /// <summary>Product photo, falling back to the placeholder from the resources.</summary>
    public class PhotoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string relativePath = value as string;
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = null;

            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                fullPath = Path.Combine(baseDirectory, relativePath);
            }

            if (fullPath == null || !File.Exists(fullPath))
            {
                fullPath = Path.Combine(baseDirectory, "picture.png");
            }

            if (!File.Exists(fullPath))
            {
                return null;
            }

            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(fullPath, UriKind.Absolute);
            image.EndInit();
            return image;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Row background: out of stock wins over a big discount, everything else stays white.
    /// </summary>
    public class RowBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Product product = value as Product;
            if (product == null)
            {
                return Brushes.White;
            }

            if (product.IsOutOfStock)
            {
                return new SolidColorBrush(Color.FromRgb(0xAD, 0xD8, 0xE6));
            }

            if (product.IsBigDiscount)
            {
                return new SolidColorBrush(Color.FromRgb(0xFF, 0xDE, 0xAD));
            }

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = value is bool && (bool)value;

            if (parameter != null && parameter.ToString() == "invert")
            {
                flag = !flag;
            }

            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class PriceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is decimal))
            {
                return string.Empty;
            }

            return ((decimal)value).ToString("N2", culture) + " ₽";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class DiscountConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int))
            {
                return string.Empty;
            }

            int discount = (int)value;
            return discount > 0 ? discount + "%" : "без скидки";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
