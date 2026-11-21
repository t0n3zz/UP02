using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Models;

namespace ToyStore.Views
{
    public partial class ProductEditWindow : Window
    {
        /// <summary>The only editor allowed to be open, so no two products change at once.</summary>
        public static ProductEditWindow Current { get; private set; }

        public static bool IsOpen
        {
            get { return Current != null; }
        }

        private readonly Product editedProduct;
        private readonly bool isNewProduct;
        private string selectedPhotoSourcePath;
        private string currentPhotoPath;
        private bool photoCleared;

        public ProductEditWindow(Product product)
        {
            InitializeComponent();

            Current = this;
            isNewProduct = product == null;
            editedProduct = product;
            currentPhotoPath = product == null ? null : product.PhotoPath;

            LoadLookups();

            if (isNewProduct)
            {
                PrepareForNewProduct();
            }
            else
            {
                FillFrom(product);
            }

            UpdatePhotoPreview();
        }

        protected override void OnClosed(EventArgs e)
        {
            Current = null;
            base.OnClosed(e);
        }

        private void LoadLookups()
        {
            try
            {
                CategoryComboBox.ItemsSource = LookupRepository.GetCategories();
                SupplierComboBox.ItemsSource = LookupRepository.GetSuppliers();
                ManufacturerComboBox.ItemsSource = LookupRepository.GetManufacturers();
                UnitComboBox.ItemsSource = LookupRepository.GetUnits();
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось загрузить справочники.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }

        private void PrepareForNewProduct()
        {
            Title = "МирИгрушек — добавление товара";
            HeaderTextBlock.Text = "Добавление товара";

            // При добавлении ID не показывается: он вычисляется при сохранении.
            IdPanel.Visibility = Visibility.Collapsed;

            CategoryComboBox.SelectedIndex = 0;
            SupplierComboBox.SelectedIndex = 0;
            ManufacturerComboBox.SelectedIndex = 0;
            UnitComboBox.SelectedIndex = 0;
            PriceTextBox.Text = "0,00";
            StockTextBox.Text = "0";
            DiscountTextBox.Text = "0";
        }

        private void FillFrom(Product product)
        {
            Title = "МирИгрушек — редактирование товара";
            HeaderTextBlock.Text = "Редактирование товара";

            IdTextBox.Text = product.ProductId.ToString(CultureInfo.CurrentCulture);
            ArticleTextBox.Text = product.Article;
            TitleTextBox.Text = product.Title;
            DescriptionTextBox.Text = product.Description;
            PriceTextBox.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
            StockTextBox.Text = product.StockQuantity.ToString(CultureInfo.CurrentCulture);
            DiscountTextBox.Text = product.Discount.ToString(CultureInfo.CurrentCulture);

            SelectLookup(CategoryComboBox, product.CategoryId);
            SelectLookup(SupplierComboBox, product.SupplierId);
            SelectLookup(ManufacturerComboBox, product.ManufacturerId);
            SelectLookup(UnitComboBox, product.UnitId);
        }

        private static void SelectLookup(System.Windows.Controls.ComboBox box, int id)
        {
            List<Lookup> items = box.ItemsSource as List<Lookup>;

            if (items == null)
            {
                return;
            }

            foreach (Lookup item in items)
            {
                if (item.Id == id)
                {
                    box.SelectedItem = item;
                    return;
                }
            }
        }

        private void UpdatePhotoPreview()
        {
            string path = null;

            if (selectedPhotoSourcePath != null)
            {
                path = selectedPhotoSourcePath;
            }
            else if (!photoCleared && !string.IsNullOrWhiteSpace(currentPhotoPath))
            {
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, currentPhotoPath);
            }

            if (path == null || !File.Exists(path))
            {
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "picture.png");
            }

            if (!File.Exists(path))
            {
                PhotoImage.Source = null;
                return;
            }

            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.EndInit();
            PhotoImage.Source = image;
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите изображение товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            selectedPhotoSourcePath = dialog.FileName;
            photoCleared = false;
            UpdatePhotoPreview();
        }

        private void ClearPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            selectedPhotoSourcePath = null;
            photoCleared = true;
            UpdatePhotoPreview();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            string title = TitleTextBox.Text.Trim();
            decimal price;
            int stock;
            int discount;

            string problems = Validate(article, title, out price, out stock, out discount);

            if (problems != null)
            {
                Dialogs.ShowWarning("Данные заполнены неверно:\n\n" + problems +
                                    "\nИсправьте перечисленные поля и нажмите «Сохранить» ещё раз.");
                return;
            }

            try
            {
                int productId = isNewProduct ? ProductRepository.GetNextId() : editedProduct.ProductId;

                if (ProductRepository.ArticleExists(article, productId))
                {
                    Dialogs.ShowWarning(string.Format(
                        "Товар с артикулом «{0}» уже есть в базе данных.\n\n" +
                        "Укажите другой артикул.", article));
                    ArticleTextBox.Focus();
                    return;
                }

                string photoPath = ResolvePhotoPath(article);

                Product product = new Product
                {
                    ProductId = productId,
                    Article = article,
                    Title = title,
                    Description = DescriptionTextBox.Text.Trim(),
                    CategoryId = ((Lookup)CategoryComboBox.SelectedItem).Id,
                    SupplierId = ((Lookup)SupplierComboBox.SelectedItem).Id,
                    ManufacturerId = ((Lookup)ManufacturerComboBox.SelectedItem).Id,
                    UnitId = ((Lookup)UnitComboBox.SelectedItem).Id,
                    Price = price,
                    Discount = discount,
                    StockQuantity = stock,
                    PhotoPath = photoPath
                };

                if (isNewProduct)
                {
                    ProductRepository.Insert(product);
                    Dialogs.ShowInfo("Товар добавлен.");
                }
                else
                {
                    ProductRepository.Update(product);
                    Dialogs.ShowInfo("Изменения сохранены.");
                }

                DialogResult = true;
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось сохранить товар.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }

        /// <summary>Collects every problem at once instead of reporting them one by one.</summary>
        private string Validate(string article, string title,
            out decimal price, out int stock, out int discount)
        {
            StringBuilder problems = new StringBuilder();
            price = 0;
            stock = 0;
            discount = 0;

            if (article.Length == 0)
            {
                problems.AppendLine("• не заполнен артикул;");
            }

            if (title.Length == 0)
            {
                problems.AppendLine("• не заполнено наименование товара;");
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбрана категория товара;");
            }

            if (SupplierComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбран поставщик;");
            }

            if (ManufacturerComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбран производитель;");
            }

            if (UnitComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбрана единица измерения;");
            }

            if (!TryParsePrice(PriceTextBox.Text, out price))
            {
                problems.AppendLine("• цена указана неверно: введите число, например 1414,00;");
            }
            else if (price < 0)
            {
                problems.AppendLine("• цена не может быть отрицательной;");
            }

            if (!int.TryParse(StockTextBox.Text.Trim(), out stock))
            {
                problems.AppendLine("• количество на складе должно быть целым числом;");
            }
            else if (stock < 0)
            {
                problems.AppendLine("• количество на складе не может быть отрицательным;");
            }

            if (!int.TryParse(DiscountTextBox.Text.Trim(), out discount))
            {
                problems.AppendLine("• скидка должна быть целым числом;");
            }
            else if (discount < 0 || discount > 100)
            {
                problems.AppendLine("• скидка должна быть в пределах от 0 до 100;");
            }

            return problems.Length == 0 ? null : problems.ToString();
        }

        /// <summary>Accepts both the comma and the dot as the decimal separator.</summary>
        private static bool TryParsePrice(string text, out decimal price)
        {
            string normalized = (text ?? string.Empty).Trim().Replace('.', ',');

            return decimal.TryParse(normalized, NumberStyles.Number,
                CultureInfo.GetCultureInfo("ru-RU"), out price);
        }

        /// <summary>
        /// Works out what to store in PhotoPath and keeps the folder tidy: a replaced
        /// or removed picture is deleted from disk.
        /// </summary>
        private string ResolvePhotoPath(string article)
        {
            if (selectedPhotoSourcePath != null)
            {
                string saved = ImageHelper.SaveResized(selectedPhotoSourcePath, article);

                if (!string.IsNullOrWhiteSpace(currentPhotoPath) && currentPhotoPath != saved)
                {
                    ImageHelper.DeleteIfExists(currentPhotoPath);
                }

                return saved;
            }

            if (photoCleared)
            {
                ImageHelper.DeleteIfExists(currentPhotoPath);
                return null;
            }

            return currentPhotoPath;
        }
    }
}
