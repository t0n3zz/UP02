using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BikeStore.Data;
using BikeStore.Helpers;
using BikeStore.Models;

namespace BikeStore.Views
{
    /// <summary>
    /// Страница списка товаров.
    /// </summary>
    public partial class ProductListPage : Page
    {
        private List<Product> allProducts = new List<Product>();

        /// <summary>
        /// Создаёт страницу и загружает список товаров.
        /// </summary>
        public ProductListPage()
        {
            InitializeComponent();
            DataContext = AppSession.CurrentUser;

            ApplyRole();
            LoadProducts();
        }

        /// <summary>
        /// Показывает поиск, сортировку, фильтр и кнопку добавления только доступным ролям.
        /// </summary>
        private void ApplyRole()
        {
            User user = AppSession.CurrentUser;
            ToolsPanel.Visibility = user.CanSearchAndFilter ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = user.CanEdit ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Загружает товары из базы данных и применяет текущие условия отбора.
        /// </summary>
        private void LoadProducts()
        {
            try
            {
                allProducts = ProductRepository.GetAll();
            }
            catch (Exception exception)
            {
                allProducts = new List<Product>();
                Dialogs.ShowError("Не удалось загрузить список товаров из базы данных.\n\n" +
                                  "Проверьте подключение к SQL Server и повторите попытку.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }

            ApplyFilters();
        }

        /// <summary>
        /// Пересчитывает список при изменении поиска, сортировки или фильтра.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void Filters_Changed(object sender, EventArgs e)
        {
            if (!IsInitialized)
            {
                return;
            }

            ApplyFilters();
        }

        /// <summary>
        /// Применяет к списку поиск, фильтр и сортировку совместно.
        /// </summary>
        private void ApplyFilters()
        {
            List<Product> result = new List<Product>(allProducts);

            if (AppSession.CurrentUser.CanSearchAndFilter)
            {
                // сортировка последней, иначе фильтр собьёт порядок
                result = FilterBySearch(result, SearchTextBox.Text);
                result = FilterByDiscount(result);
                Sort(result);
            }

            ProductListBox.ItemsSource = result;
        }

        /// <summary>
        /// Отбирает товары, у которых строка поиска встречается в любом текстовом поле.
        /// </summary>
        /// <param name="source">Исходный список товаров.</param>
        /// <param name="query">Строка поиска.</param>
        /// <returns>Отобранные товары.</returns>
        private static List<Product> FilterBySearch(List<Product> source, string query)
        {
            string text = (query ?? string.Empty).Trim();

            if (text.Length == 0)
            {
                return source;
            }

            List<Product> result = new List<Product>();

            foreach (Product product in source)
            {
                if (Contains(product.Title, text)
                    || Contains(product.Article, text)
                    || Contains(product.Description, text)
                    || Contains(product.CategoryTitle, text)
                    || Contains(product.SupplierTitle, text)
                    || Contains(product.ManufacturerTitle, text)
                    || Contains(product.UnitTitle, text))
                {
                    result.Add(product);
                }
            }

            return result;
        }

        /// <summary>
        /// Проверяет вхождение подстроки без учёта регистра.
        /// </summary>
        /// <param name="source">Исходный список.</param>
        /// <param name="query">Строка поиска.</param>
        /// <returns>true, если подстрока найдена.</returns>
        private static bool Contains(string source, string query)
        {
            return source != null
                && source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        /// <summary>
        /// Отбирает товары, скидка которых попадает в выбранный диапазон.
        /// </summary>
        /// <param name="source">Исходный список.</param>
        /// <returns>Отобранные товары.</returns>
        private List<Product> FilterByDiscount(List<Product> source)
        {
            int minDiscount;
            int maxDiscount;

            // скидка в БД целая, так что 0-11,99% это просто 0..11
            switch (DiscountComboBox.SelectedIndex)
            {
                case 1:
                    minDiscount = 0;
                    maxDiscount = 11;
                    break;
                case 2:
                    minDiscount = 12;
                    maxDiscount = 18;
                    break;
                case 3:
                    minDiscount = 19;
                    maxDiscount = 100;
                    break;
                default:
                    return source;
            }

            List<Product> result = new List<Product>();

            foreach (Product product in source)
            {
                if (product.Discount >= minDiscount && product.Discount <= maxDiscount)
                {
                    result.Add(product);
                }
            }

            return result;
        }

        /// <summary>
        /// Сортирует товары согласно выбранному режиму.
        /// </summary>
        /// <param name="products">Сортируемый список товаров.</param>
        private void Sort(List<Product> products)
        {
            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    products.Sort((left, right) => left.Price.CompareTo(right.Price));
                    break;
                case 2:
                    products.Sort((left, right) => right.Price.CompareTo(left.Price));
                    break;
                case 3:
                    products.Sort((left, right) => left.StockQuantity.CompareTo(right.StockQuantity));
                    break;
                case 4:
                    products.Sort((left, right) => right.StockQuantity.CompareTo(left.StockQuantity));
                    break;
                case 5:
                    products.Sort((left, right) => left.Discount.CompareTo(right.Discount));
                    break;
                case 6:
                    products.Sort((left, right) => right.Discount.CompareTo(left.Discount));
                    break;
            }
        }

        /// <summary>
        /// Открывает форму редактирования товара по щелчку на строке (только для администратора).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ProductRow_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!AppSession.CurrentUser.CanEdit)
            {
                return;
            }

            FrameworkElement row = sender as FrameworkElement;
            Product product = row == null ? null : row.DataContext as Product;

            if (product != null)
            {
                OpenEditor(product);
            }
        }

        /// <summary>
        /// Открывает форму добавления товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        /// <summary>
        /// Открывает форму товара, не допуская второго открытого окна редактирования, и обновляет список после сохранения.
        /// </summary>
        /// <param name="product">Товар для редактирования или null для добавления.</param>
        private void OpenEditor(Product product)
        {
            if (ProductEditWindow.IsOpen)
            {
                Dialogs.ShowWarning("Окно редактирования товара уже открыто.\n\n" +
                                    "Закончите правку текущего товара и закройте окно, " +
                                    "затем откройте следующий.");
                ProductEditWindow.Current.Activate();
                return;
            }

            ProductEditWindow editor = new ProductEditWindow(product);
            editor.Owner = Window.GetWindow(this);

            if (editor.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        /// <summary>
        /// Удаляет товар после подтверждения, если он не входит в заказы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            Button button = sender as Button;
            Product product = button == null ? null : button.DataContext as Product;

            if (product == null)
            {
                return;
            }

            try
            {
                if (ProductRepository.IsUsedInOrders(product.ProductId))
                {
                    Dialogs.ShowWarning(string.Format(
                        "Товар «{0}» нельзя удалить: он входит в оформленные заказы.\n\n" +
                        "Сначала удалите или измените заказы с этим товаром, " +
                        "затем повторите удаление.", product.Title));
                    return;
                }

                if (!Dialogs.Confirm(string.Format(
                        "Удалить товар «{0}» (артикул {1})?\n\n" +
                        "Действие необратимо: запись будет удалена из базы данных.",
                        product.Title, product.Article)))
                {
                    return;
                }

                ProductRepository.Delete(product.ProductId);
                ImageHelper.Delete(product.PhotoPath);
                Dialogs.ShowInfo("Товар удалён.");
                LoadProducts();
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось удалить товар.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }
    }
}
