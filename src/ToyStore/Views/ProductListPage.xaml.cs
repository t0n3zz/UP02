using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Models;

namespace ToyStore.Views
{
    public partial class ProductListPage : Page
    {
        private List<Product> allProducts = new List<Product>();

        public ProductListPage()
        {
            InitializeComponent();

            // Шапка карточки берёт CanEdit отсюда, поэтому страница знает текущего пользователя.
            DataContext = AppSession.CurrentUser;

            ApplyRole();
            LoadSuppliers();
            LoadProducts();
        }

        /// <summary>Guests and clients see a plain list: no search, no sorting, no filtering.</summary>
        private void ApplyRole()
        {
            User user = AppSession.CurrentUser;
            ToolsPanel.Visibility = user.CanSearchAndFilter ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = user.CanEdit ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadSuppliers()
        {
            try
            {
                SupplierComboBox.ItemsSource = LookupRepository.GetSuppliersWithAll();
                SupplierComboBox.SelectedIndex = 0;
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось загрузить список поставщиков.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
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
            // Конструктор ещё не отработал — элементов списка пока нет.
            if (!IsInitialized)
            {
                return;
            }

            ApplyFilters();
        }

        /// <summary>
        /// Search, supplier filter and sorting are applied together, in that order,
        /// so the chosen sorting survives every change of the other two.
        /// </summary>
        private void ApplyFilters()
        {
            List<Product> result = new List<Product>(allProducts);

            if (AppSession.CurrentUser.CanSearchAndFilter)
            {
                result = FilterBySearch(result, SearchTextBox.Text);
                result = FilterBySupplier(result);
                Sort(result);
            }

            ProductListBox.ItemsSource = result;
            CountTextBlock.Text = string.Format("Показано товаров: {0} из {1}",
                result.Count, allProducts.Count);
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

        private List<Product> FilterBySupplier(List<Product> source)
        {
            Lookup selected = SupplierComboBox.SelectedItem as Lookup;

            // Id = 0 — пункт «Все поставщики», фильтр сброшен.
            if (selected == null || selected.Id == 0)
            {
                return source;
            }

            List<Product> result = new List<Product>();

            foreach (Product product in source)
            {
                if (product.SupplierId == selected.Id)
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

        /// <summary>
        /// Opens the product form. Only one editor may be open at a time, so the
        /// administrator cannot change several products by accident.
        /// </summary>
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
            bool? saved = editor.ShowDialog();

            if (saved == true)
            {
                LoadProducts();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Иначе клик уйдёт в строку и откроет форму редактирования.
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
                ImageHelper.DeleteIfExists(product.PhotoPath);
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
