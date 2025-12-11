using pract_15.Models;
using pract_15.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace pract_15.Pages
{
    /// <summary>
    /// Логика взаимодействия для Mainpage.xaml
    /// </summary>
    public partial class Mainpage : Page
    {
        public ElectroShopDbContext db = DBService.Instance.Context;
        public ObservableCollection<Product> products { get; set; } = new();

        public Mainpage()
        {
            InitializeComponent();
            LoadList();
        }

        public void LoadList()
        {
            products.Clear();
            foreach (var form in db.Products.ToList())
                products.Add(form);
        }

    }
}
