using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using BikeStore.Data;
using BikeStore.Helpers;
using BikeStore.Models;

namespace BikeStore.Views
{
    /// <summary>
    /// Окно входа в систему.
    /// </summary>
    public partial class LoginWindow : Window
    {
        /// <summary>
        /// Создаёт окно входа и загружает логотип.
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();
            LoadLogo();
            LoginTextBox.Focus();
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
        /// Выполняет вход по нажатию кнопки «Войти».
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            SignIn();
        }

        /// <summary>
        /// Выполняет вход по нажатию Enter в поле пароля.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void PasswordBoxField_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SignIn();
            }
        }

        /// <summary>
        /// Проверяет заполнение полей и учётные данные и открывает главное окно.
        /// </summary>
        private void SignIn()
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBoxField.Password;

            if (login.Length == 0)
            {
                Dialogs.ShowWarning("Не заполнено поле «Логин».\n\n" +
                                    "Введите логин учётной записи и повторите вход.");
                LoginTextBox.Focus();
                return;
            }

            if (password.Length == 0)
            {
                Dialogs.ShowWarning("Не заполнено поле «Пароль».\n\n" +
                                    "Введите пароль учётной записи и повторите вход.");
                PasswordBoxField.Focus();
                return;
            }

            User user;

            try
            {
                user = UserRepository.Authenticate(login, password);
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось обратиться к базе данных при проверке учётной записи.\n\n" +
                                  "Текст ошибки: " + exception.Message);
                return;
            }

            if (user == null)
            {
                Dialogs.ShowError("Неверный логин или пароль.\n\n" +
                                  "Проверьте раскладку клавиатуры и регистр символов, " +
                                  "затем повторите попытку входа.");
                PasswordBoxField.Clear();
                PasswordBoxField.Focus();
                return;
            }

            OpenMainWindow(user);
        }

        /// <summary>
        /// Открывает главное окно в роли гостя.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.SignInAsGuest();
            OpenMainWindow(AppSession.CurrentUser);
        }

        /// <summary>
        /// Сохраняет пользователя в сеансе, открывает главное окно и закрывает окно входа.
        /// </summary>
        /// <param name="user">Пользователь, выполнивший вход.</param>
        private void OpenMainWindow(User user)
        {
            AppSession.CurrentUser = user;
            MainWindow main = new MainWindow();
            main.Show();
            Close();
        }
    }
}
