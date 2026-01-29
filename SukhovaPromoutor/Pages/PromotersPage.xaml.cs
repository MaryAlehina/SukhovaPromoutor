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
    /// Логика взаимодействия для PromotersPage.xaml
    /// </summary>
    public partial class PromotersPage : Page
    {
        public class Promoter
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string City { get; set; }
            public string Status { get; set; }
            public double Rating { get; set; }
        }

        private List<Promoter> allPromoters = new List<Promoter>();
        public PromotersPage()
        {
            InitializeComponent();
            LoadPromoters();
        }

        private void LoadPromoters()
        {
            // Статические данные промоутеров
            allPromoters = new List<Promoter>
            {
                new Promoter { Id = 1, FullName = "Иванов Иван Иванович", Phone = "+7(999)123-45-67", City = "Москва", Status = "Активный", Rating = 4.8 },
                new Promoter { Id = 2, FullName = "Петрова Анна Сергеевна", Phone = "+7(999)234-56-78", City = "Санкт-Петербург", Status = "Активный", Rating = 4.9 },
                new Promoter { Id = 3, FullName = "Сидоров Алексей Петрович", Phone = "+7(999)345-67-89", City = "Москва", Status = "В отпуске", Rating = 4.5 },
                new Promoter { Id = 4, FullName = "Козлова Мария Владимировна", Phone = "+7(999)456-78-90", City = "Новосибирск", Status = "Активный", Rating = 4.7 },
                new Promoter { Id = 5, FullName = "Николаев Дмитрий Алексеевич", Phone = "+7(999)567-89-01", City = "Екатеринбург", Status = "Неактивный", Rating = 4.3 },
                new Promoter { Id = 6, FullName = "Федорова Ольга Игоревна", Phone = "+7(999)678-90-12", City = "Москва", Status = "Активный", Rating = 4.6 },
                new Promoter { Id = 7, FullName = "Васильев Павел Николаевич", Phone = "+7(999)789-01-23", City = "Санкт-Петербург", Status = "Активный", Rating = 4.8 },
                new Promoter { Id = 8, FullName = "Андреева Екатерина Викторовна", Phone = "+7(999)890-12-34", City = "Новосибирск", Status = "В отпуске", Rating = 4.4 }
            };

            PromotersListView.ItemsSource = allPromoters;
        }

        

        
    }
}