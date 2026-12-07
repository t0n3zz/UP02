using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BikeStore.Models;

namespace BikeStore.Helpers
{
    /// <summary>
    /// Преобразует относительный путь к фото товара в изображение; при отсутствии файла подставляет заглушку picture.png.
    /// </summary>
    public class PhotoConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение привязки для отображения.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Значение для отображения.</returns>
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

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Не возвращает значение.</returns>
        /// <exception cref="NotSupportedException">Вызывается всегда.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Определяет цвет фона строки товара по размеру скидки и наличию товара на складе.
    /// </summary>
    public class RowBackgroundConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение привязки для отображения.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Значение для отображения.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Product product = value as Product;
            if (product == null)
            {
                return Brushes.White;
            }

            // если товара нет на складе, серый важнее скидки
            if (product.IsOutOfStock)
            {
                return new SolidColorBrush(Color.FromRgb(0xBE, 0xBE, 0xBE));
            }

            if (product.IsBigDiscount)
            {
                return new SolidColorBrush(Color.FromRgb(0x48, 0x3D, 0x8B));
            }

            return Brushes.White;
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Не возвращает значение.</returns>
        /// <exception cref="NotSupportedException">Вызывается всегда.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Определяет цвет текста строки товара, чтобы он оставался читаемым на тёмной подсветке.
    /// </summary>
    public class RowForegroundConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение привязки для отображения.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Значение для отображения.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Product product = value as Product;

            if (product != null && product.IsBigDiscount && !product.IsOutOfStock)
            {
                return Brushes.White;
            }

            return Brushes.Black;
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Не возвращает значение.</returns>
        /// <exception cref="NotSupportedException">Вызывается всегда.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Преобразует логическое значение в видимость элемента; параметр invert инвертирует результат.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение привязки для отображения.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Значение для отображения.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = value is bool && (bool)value;

            if (parameter != null && parameter.ToString() == "invert")
            {
                flag = !flag;
            }

            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Не возвращает значение.</returns>
        /// <exception cref="NotSupportedException">Вызывается всегда.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Форматирует цену в рублях с двумя знаками после запятой.
    /// </summary>
    public class PriceConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение привязки для отображения.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Значение для отображения.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is decimal))
            {
                return string.Empty;
            }

            return ((decimal)value).ToString("N2", culture) + " ₽";
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Не возвращает значение.</returns>
        /// <exception cref="NotSupportedException">Вызывается всегда.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Форматирует размер скидки в процентах.
    /// </summary>
    public class DiscountConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение привязки для отображения.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Значение для отображения.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is int))
            {
                return string.Empty;
            }

            int discount = (int)value;
            return discount > 0 ? discount + "%" : "без скидки";
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="targetType">Тип целевого свойства.</param>
        /// <param name="parameter">Параметр конвертера.</param>
        /// <param name="culture">Культура для форматирования.</param>
        /// <returns>Не возвращает значение.</returns>
        /// <exception cref="NotSupportedException">Вызывается всегда.</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
