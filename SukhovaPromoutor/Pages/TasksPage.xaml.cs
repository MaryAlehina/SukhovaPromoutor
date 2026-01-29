using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SukhovaPromoutor.Pages
{
    /// <summary>
    /// Логика взаимодействия для TasksPage.xaml
    /// </summary>
    public partial class TasksPage : Page
    {
        public class TaskItem
        {
            public string Description { get; set; }
            public string PromoterName { get; set; }
            public string Deadline { get; set; }
            public string Priority { get; set; }
            public string Status { get; set; }
        }

        private List<TaskItem> tasks = new List<TaskItem>();
        public TasksPage()
        {
            InitializeComponent();
            LoadTasks();
        }

        private void LoadTasks()
        {
            // Статические данные заданий
            tasks = new List<TaskItem>
            {
                new TaskItem { Description = "Раздача флаеров у метро", PromoterName = "Иванов И.И.", Deadline = "15.12.2024", Priority = "Средний", Status = "В процессе" },
                new TaskItem { Description = "Проведение опроса", PromoterName = "Петрова А.С.", Deadline = "20.12.2024", Priority = "Высокий", Status = "Новое" },
                new TaskItem { Description = "Установка баннера", PromoterName = "Сидоров А.П.", Deadline = "10.12.2024", Priority = "Низкий", Status = "Завершено" },
                new TaskItem { Description = "Демонстрация продукта", PromoterName = "Козлова М.В.", Deadline = "25.12.2024", Priority = "Высокий", Status = "Новое" }
            };

            TasksListView.ItemsSource = tasks;
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TaskDescriptionTextBox.Text))
            {
                MessageBox.Show("Введите описание задания!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newTask = new TaskItem
            {
                Description = TaskDescriptionTextBox.Text,
                PromoterName = (PromoterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не выбран",
                Deadline = DeadlineDatePicker.SelectedDate?.ToString("dd.MM.yyyy") ?? "Не указана",
                Priority = (PriorityComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Средний",
                Status = "Новое"
            };

            tasks.Add(newTask);
            TasksListView.ItemsSource = null;
            TasksListView.ItemsSource = tasks;

            MessageBox.Show("Задание успешно добавлено!", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);

            // Очистка полей
            TaskDescriptionTextBox.Text = "";
            PromoterComboBox.SelectedIndex = -1;
            PriorityComboBox.SelectedIndex = -1;
            DeadlineDatePicker.SelectedDate = null;
        }
    }
}