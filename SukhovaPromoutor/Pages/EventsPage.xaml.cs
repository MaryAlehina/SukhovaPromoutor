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
    /// Логика взаимодействия для EventsPage.xaml
    /// </summary>
    public partial class EventsPage : Page
    {
        public class Event
        {
            public string Title { get; set; }
            public string Date { get; set; }
            public string Location { get; set; }
            public int PromotersCount { get; set; }
            public string Status { get; set; }
            public string Budget { get; set; }
        }
        public EventsPage()
        {
            InitializeComponent();
            LoadEvents();
        }

        private void LoadEvents()
        {
            // Статические данные мероприятий
            var events = new List<Event>
            {
                new Event { Title = "Презентация нового продукта", Date = "15.12.2024", Location = "ТРЦ 'Европейский'", PromotersCount = 5, Status = "Запланировано", Budget = "50 000 руб." },
                new Event { Title = "Рекламная акция в метро", Date = "20.12.2024", Location = "Станция метро 'Пушкинская'", PromotersCount = 10, Status = "В процессе", Budget = "75 000 руб." },
                new Event { Title = "Семейный фестиваль", Date = "25.12.2024", Location = "Парк Горького", PromotersCount = 15, Status = "Запланировано", Budget = "120 000 руб." },
                new Event { Title = "Раздача образцов", Date = "10.12.2024", Location = "ТЦ 'Афимолл'", PromotersCount = 8, Status = "Завершено", Budget = "40 000 руб." },
                new Event { Title = "Ночной промо-ивент", Date = "30.12.2024", Location = "Клуб 'Крылья'", PromotersCount = 6, Status = "Запланировано", Budget = "80 000 руб." }
            };

            EventsListView.ItemsSource = events;
        }
    }
}