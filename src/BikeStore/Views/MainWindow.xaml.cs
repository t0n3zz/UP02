using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using BikeStore.Helpers;
using BikeStore.Models;

namespace BikeStore.Views
{
    /// <summary>
    /// Главное окно: шапка с логотипом и ФИО пользователя, навигация между страницами.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Создаёт главное окно, настраивает его под роль пользователя и открывает список товаров.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            LoadLogo();
            ApplyRole();
            MainFrame.Navigate(new ProductListPage());
        }

        /// <summary>
        /// Загружает логотип компании из папки приложения.
        /// </summary>
        private void LoadLogo()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");

            if (File.Exists(path))
            {
                BitmapImage logo = new BitmapImage();
                logo.BeginInit();
                logo.CacheOption = BitmapCacheOption.OnLoad;
                logo.UriSource = new Uri(path, UriKind.Absolute);
                logo.EndInit();
                LogoImage.Source = logo;
            }
        }

        /// <summary>
        /// Выводит ФИО и роль пользователя и показывает кнопки, доступные роли.
        /// </summary>
        private void ApplyRole()
        {
            User user = AppSession.CurrentUser;

            UserNameTextBlock.Text = user.FullName;
            UserRoleTextBlock.Text = user.RoleTitle;
            OrdersButton.Visibility = user.CanSeeOrders ? Visibility.Visible : Visibility.Collapsed;
            SignOutButton.Content = user.RoleTitle == Role.Guest ? "Ко входу" : "Выход";
        }

        /// <summary>
        /// Обновляет заголовок окна и доступность кнопки «Назад» после перехода.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            BackButton.IsEnabled = MainFrame.CanGoBack;

            System.Windows.Controls.Page page = e.Content as System.Windows.Controls.Page;
            string pageTitle = page == null ? string.Empty : page.Title;

            Title = string.IsNullOrEmpty(pageTitle)
                ? "ВелосипедДрайв"
                : "ВелосипедДрайв — " + pageTitle;
        }

        /// <summary>
        /// Возвращает на предыдущую страницу.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        /// <summary>
        /// Открывает список товаров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductListPage());
        }

        /// <summary>
        /// Открывает список заказов.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderListPage());
        }

        /// <summary>
        /// После подтверждения завершает сеанс и возвращает к окну входа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Dialogs.Confirm("Выйти из учётной записи и вернуться к окну входа?"))
            {
                return;
            }

            AppSession.SignOut();
            new LoginWindow().Show();
            Close();
        }
    }
}
