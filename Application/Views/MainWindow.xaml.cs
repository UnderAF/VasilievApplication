using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Application.Services;
using Application.Helpers;
using Application.Models;

namespace Application
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient;
        private const string ANIMALS_API_URL = "https://cl621453.tw1.ru/Vasiliev/animals.php";
        private const string REQUEST_API_URL = "https://cl621453.tw1.ru/Vasiliev/request_adoption.php";
        private TextBlock? _selectedMenuItem;
        private string _userRole = "user";
        private int _userId = 0;
        private string _userName = "";
        private string _userPhone = "";

        public ObservableCollection<Animal> Animals { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            Animals = new ObservableCollection<Animal>();
            ListAnimals.ItemsSource = Animals;
            ListAnimals.MouseDoubleClick += ListAnimals_MouseDoubleClick;
            Loaded += MainWindow_Loaded;
        }

        private void ListAnimals_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_userRole != "admin") return;

            var selectedAnimal = ListAnimals.SelectedItem as Animal;
            if (selectedAnimal == null) return;

            var dialog = new EditAnimalDialog(selectedAnimal);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                LoadAnimals();
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _userRole = App.Current.Properties["UserRole"]?.ToString() ?? "user";
            _userId = (int)(App.Current.Properties["UserId"] ?? 0);
            _userName = App.Current.Properties["UserName"]?.ToString() ?? "";
            _userPhone = App.Current.Properties["UserPhone"]?.ToString() ?? "";

            if (_userRole != "admin")
            {
                MenuItemAddAnimal.Visibility = Visibility.Hidden;
                MenuItemOwners.Visibility = Visibility.Hidden;
                MenuItemEditing.Visibility = Visibility.Hidden;
                MenuItemExport.Visibility = Visibility.Collapsed;
            }

            LoadAnimals();
            SetSelectedMenuItem(MenuItemAnimals);
        }

        private async System.Threading.Tasks.Task LoadAnimals()
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                HttpResponseMessage response = await _httpClient.GetAsync(ANIMALS_API_URL);
                string responseBody = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<AnimalsResponse>(responseBody);

                if (result != null && result.success && result.data != null)
                {
                    Animals.Clear();
                    foreach (var animal in result.data)
                    {
                        Animals.Add(animal);
                    }
                }
                else
                {
                    MessageBox.Show("Не удалось загрузить список животных", "Ошибка",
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

        private void ExportAnimals()
        {
            if (Animals.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new Window
            {
                Title = "Выберите формат экспорта",
                Width = 300,
                Height = 280,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };

            var stackPanel = new StackPanel { Margin = new Thickness(20) };

            var txtBtn = new Button { Content = "📄 Экспорт в TXT", Height = 40, Margin = new Thickness(0, 0, 0, 10), Cursor = Cursors.Hand };
            var excelBtn = new Button { Content = "📊 Экспорт в Excel", Height = 40, Margin = new Thickness(0, 0, 0, 10), Cursor = Cursors.Hand };
            var pdfBtn = new Button { Content = "📑 Экспорт в PDF", Height = 40, Margin = new Thickness(0, 0, 0, 10), Cursor = Cursors.Hand };
            var cancelBtn = new Button { Content = "Отмена", Height = 35, Cursor = Cursors.Hand };

            txtBtn.Click += (s, e) => { dialog.Close(); ExportToFile("txt"); };
            excelBtn.Click += (s, e) => { dialog.Close(); ExportToFile("xlsx"); };
            pdfBtn.Click += (s, e) => { dialog.Close(); ExportToFile("pdf"); };
            cancelBtn.Click += (s, e) => dialog.Close();

            stackPanel.Children.Add(txtBtn);
            stackPanel.Children.Add(excelBtn);
            stackPanel.Children.Add(pdfBtn);
            stackPanel.Children.Add(cancelBtn);

            dialog.Content = stackPanel;
            dialog.ShowDialog();
        }

        private async void ExportToFile(string format)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = format == "txt" ? "Текстовые файлы (*.txt)|*.txt" :
                             format == "xlsx" ? "Excel файлы (*.xlsx)|*.xlsx" :
                             "PDF файлы (*.pdf)|*.pdf",
                    DefaultExt = format,
                    FileName = $"Животные_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    var exportService = new ExportService();

                    switch (format)
                    {
                        case "txt":
                            exportService.ExportToTxt(new List<Animal>(Animals), saveDialog.FileName);
                            break;
                        case "xlsx":
                            exportService.ExportToExcel(new List<Animal>(Animals), saveDialog.FileName);
                            break;
                        case "pdf":
                            exportService.ExportToPdf(new List<Animal>(Animals), saveDialog.FileName);
                            break;
                    }

                    MessageBox.Show($"Экспорт завершён!\nФайл сохранён:\n{saveDialog.FileName}", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }
        private void SetSelectedMenuItem(TextBlock menuItem)
        {
            if (_selectedMenuItem != null && _selectedMenuItem != menuItem)
            {
                if (_selectedMenuItem.Text.StartsWith("- "))
                    _selectedMenuItem.Text = _selectedMenuItem.Text.Substring(2);
                _selectedMenuItem.FontSize = 22;
            }

            if (!menuItem.Text.StartsWith("- "))
                menuItem.Text = "- " + menuItem.Text;
            menuItem.FontSize = 24;
            _selectedMenuItem = menuItem;
        }

        private void MenuItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var textBlock = sender as TextBlock;
            if (textBlock != null)
            {
                SetSelectedMenuItem(textBlock);
                string menuText = textBlock.Text.Replace("- ", "");

                switch (menuText)
                {
                    case "Животные":
                        LoadAnimals();
                        break;
                    case "Добавление":
                        if (_userRole == "admin")
                        {
                            var dialog = new AddAnimalDialog();
                            dialog.Owner = this;
                            if (dialog.ShowDialog() == true)
                            {
                                LoadAnimals();
                            }
                        }
                        break;
                    case "Редактировать":
                        if (_userRole == "admin")
                        {
                            var selectedAnimal = ListAnimals.SelectedItem as Animal;
                            if (selectedAnimal == null)
                            {
                                MessageBox.Show("Сначала выберите животное в списке", "Информация",
                                              MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            else
                            {
                                var dialog = new EditAnimalDialog(selectedAnimal);
                                dialog.Owner = this;
                                if (dialog.ShowDialog() == true)
                                {
                                    LoadAnimals();
                                }
                            }
                        }
                        break;
                    case "Пользователи":
                        if (_userRole == "admin")
                        {
                            var usersWindow = new UsersWindow(_userId);
                            usersWindow.Owner = this;
                            usersWindow.ShowDialog();
                        }
                        break;
                    case "Экспорт":
                        if (_userRole == "admin")
                        {
                            ExportAnimals();
                        }
                        break;
                    default:
                        MessageBox.Show($"Раздел '{menuText}' в разработке");
                        break;
                }
            }
        }
    }
}