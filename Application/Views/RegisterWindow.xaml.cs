using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using Application.Models;
using Application.Services;
using Application.Helpers;

namespace Application
{
    public partial class RegisterWindow : Window
    {
        private readonly HttpClient _httpClient;
        private const string ADD_USER_API_URL = "https://cl621453.tw1.ru/Vasiliev/add_user.php";

        public RegisterWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(fullName))
            {
                ShowStatus("Введите ФИО");
                return;
            }

            if (string.IsNullOrEmpty(login))
            {
                ShowStatus("Введите логин");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowStatus("Введите пароль");
                return;
            }

            if (password != confirmPassword)
            {
                ShowStatus("Пароли не совпадают");
                return;
            }

            if (password.Length < 4)
            {
                ShowStatus("Пароль должен быть не менее 4 символов");
                return;
            }

            RegisterButton.IsEnabled = false;
            RegisterButton.Content = "Регистрация...";

            try
            {
                var userData = new
                {
                    username = login,
                    password = password,
                    full_name = fullName
                };

                string json = JsonSerializer.Serialize(userData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(ADD_USER_API_URL, content);
                string responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<RegisterResponse>(responseBody);

                if (result != null && result.success)
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowStatus(result?.message ?? "Ошибка при регистрации");
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Ошибка: {ex.Message}");
            }
            finally
            {
                RegisterButton.IsEnabled = true;
                RegisterButton.Content = "Зарегистрироваться";
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowStatus(string message)
        {
            StatusText.Text = message;
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, ev) => { StatusText.Text = ""; timer.Stop(); };
            timer.Start();
        }
    }
}