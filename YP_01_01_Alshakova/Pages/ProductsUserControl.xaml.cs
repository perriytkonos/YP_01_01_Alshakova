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
using YP_01_01_Alshakova.Database;
using System.Data.Entity;

namespace YP_01_01_Alshakova.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsUserControl.xaml
    /// </summary>
    public partial class ProductsUserControl : UserControl
    {
        public event Action<Shoes> ProductSelected;
        public ProductsUserControl()
        {
            InitializeComponent();
            UpdateShoes();
        }

        private void ShoeList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ProductSelected?.Invoke(ShoeList.SelectedItem as Shoes);
        }
        public void UpdateShoes()
        {
            using (var db = new YPEntities())
            {
                var shoes = db.Shoes
                .Include(s => s.ShoeCategories)
                .Include(s => s.Suppliers)
                .Include(s => s.Makers)
                .Include(s => s.Units)
                .Include(s => s.ShoeNames)
                .ToList();

                this.DataContext = shoes;
            }
        }
    }
}
