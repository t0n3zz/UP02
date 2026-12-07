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
    public partial class ProductListPage : Page
    {
        private List<Product> allProducts = new List<Product>();

        public ProductListPage()
        {
            InitializeComponent();
            DataContext = AppSession.CurrentUser;

            ApplyRole();
            LoadProducts();
        }

        private void ApplyRole()
        {
            User user = AppSession.CurrentUser;
            ToolsPanel.Visibility = user.CanSearchAndFilter ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = user.CanEdit ? Visibility.Visible : Visibility.Collapsed;
        }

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

        private void Filters_Changed(object sender, EventArgs e)
        {
            if (!IsInitialized)
            {
                return;
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            List<Product> result = new List<Product>(allProducts);

            if (AppSession.CurrentUser.CanSearchAndFilter)
            {
                // Порядок важен: сортировка идёт последней, поэтому выбранный
                // пользователем порядок сохраняется при смене поиска и фильтра.
                result = FilterBySearch(result, SearchTextBox.Text);
                result = FilterByDiscount(result);
                Sort(result);
            }

            ProductListBox.ItemsSource = result;
        }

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

        private static bool Contains(string source, string query)
        {
            return source != null
                && source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private List<Product> FilterByDiscount(List<Product> source)
        {
            int minDiscount;
            int maxDiscount;

            // Скидка хранится целым числом, поэтому «0-11,99%» — это 0..11, «12-18,99%» — 12..18.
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

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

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

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Без этого клик всплывёт до строки списка и откроет форму редактирования.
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
