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
    /// Логика взаимодействия для MainMenuPage.xaml
    /// </summary>
    public partial class MainMenuPage : Page
    {
        public MainMenuPage()
        {
            InitializeComponent();
            // По умолчанию открываем страницу промоутеров
            ContentFrame.Navigate(new PromotersPage());
        }

        private void PromotersButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new PromotersPage());
        }

        private void EventsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new EventsPage());
        }

        private void TasksButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new TasksPage());
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ReportsPage());
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ProfilePage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти?",
                "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow.Instance.NavigateTo(new LoginPage());
            }
        }
    }
}