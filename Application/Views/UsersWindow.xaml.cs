using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Application.Models;
using Application.Services;
using Application.Helpers;

namespace Application
{
    public partial class UsersWindow : Window
    {
        private readonly HttpClient _httpClient;
        private const string GET_USERS_URL = "https://cl621453.tw1.ru/Vasiliev/get_users.php";
        private const string DELETE_USER_URL = "https://cl621453.tw1.ru/Vasiliev/delete_user.php";

        public ObservableCollection<User> Users { get; set; }
        private int _currentUserId;

        public UsersWindow(int currentUserId)
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            Users = new ObservableCollection<User>();
            UsersListBox.ItemsSource = Users;
            _currentUserId = currentUserId;
            Loaded += UsersWindow_Loaded;
        }

        private async void UsersWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadUsers();
        }

        private async System.Threading.Tasks.Task LoadUsers()
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                var response = await _httpClient.GetAsync(GET_USERS_URL);
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<UsersResponse>(content);

                if (result != null && result.success && result.data != null)
                {
                    Users.Clear();
                    foreach (var user in result.data)
                    {
                        Users.Add(user);
                    }
                }
                else
                {
                    MessageBox.Show("Не удалось загрузить список пользователей", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private async void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var user = button?.Tag as User;

            if (user == null) return;

            if (user.id == _currentUserId)
            {
                MessageBox.Show("Вы не можете удалить самого себя!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{user.full_name}' (логин: {user.username})?\n\nЭто действие нельзя отменить.",
                                        "Подтверждение удаления",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            button.IsEnabled = false;
            button.Content = "...";

            try
            {
                var data = new { id = user.id };
                string json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(DELETE_USER_URL, content);
                var responseBody = await response.Content.ReadAsStringAsync();
                var deleteResult = JsonSerializer.Deserialize<DeleteResponse>(responseBody);

                if (deleteResult != null && deleteResult.success)
                {
                    Users.Remove(user);
                    ShowStatus("Пользователь удалён");
                }
                else
                {
                    ShowStatus(deleteResult?.message ?? "Ошибка при удалении");
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Ошибка: {ex.Message}");
            }
            finally
            {
                button.IsEnabled = true;
                button.Content = "Удалить";
            }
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

    public class UsersResponse
    {
        public bool success { get; set; }
        public System.Collections.Generic.List<User>? data { get; set; }
    }
}