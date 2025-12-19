using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using YP_01_01_Alshakova.Database;

namespace YP_01_01_Alshakova.Pages
{
    /// <summary>
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        public ClientPage()
        {
            InitializeComponent();
            UpdateShoes();
        }

        public void UpdateShoes()
        {
            using(var db = new YPEntities())
            {
                var shoes = db.Shoes
                .Include(s => s.ShoeCategories)
                .Include(s => s.Suppliers)
                .Include(s => s.Makers)
                .Include(s => s.Units)
                .Include(s => s.ShoeNames)
                .ToList();

                MyProductsUserControl.DataContext = shoes;
            }
        }
    }
}
