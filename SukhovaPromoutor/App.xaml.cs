using SukhovaPromoutor.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SukhovaPromoutor
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Сухова_ПромоуторскоеАгенствоEntities context = new Сухова_ПромоуторскоеАгенствоEntities();
    }
}
