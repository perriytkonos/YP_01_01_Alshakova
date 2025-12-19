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
using System.IO;
using System.Reflection;


namespace YP_01_01_Alshakova.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsWithFiltersUserControl.xaml
    /// </summary>
    public partial class ProductsWithFiltersUserControl : UserControl
    {
        private bool isAdmin = false;
        private Users user = null;
        public ProductsWithFiltersUserControl()
        {
            InitializeComponent();
            CheckAdmin();
            UpdateShoes();
            SetCB();
            MyProductsUserControl.ProductSelected += AddEditShoe;
        }

        public void AddEditShoe(Shoes shoe)
        {
            if (isAdmin)
            {
                var win = new AddEditShoeWindow(shoe);
                win.ShowDialog();
                UpdateShoes();
            }
        }
        public void CheckAdmin()
        {
            // Проверка на администратора
            user = UserSession.user;
            if (user != null)
            {
                if (user.Roles.Name == "Администратор")
                {
                    isAdmin = true;
                }
            }

            if (!isAdmin)
            {
                ButtonDelete.Visibility = Visibility.Hidden;
                ButtonAdd.Visibility = Visibility.Hidden;
            }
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

                MyProductsUserControl.DataContext = shoes;
            }
        }
        public void SetCB()
        {
            using (var db = new YPEntities())
            {
                var shoeCategories = db.ShoeCategories.ToList();
                var shoeNames = db.ShoeNames.ToList();
                var makers = db.Makers.ToList();
                var suppliers = db.Suppliers.ToList();

                CBShoeCategory.ItemsSource = shoeCategories;
                CBShoeName.ItemsSource = shoeNames;
                CBMaker.ItemsSource = makers;
                CBSupplier.ItemsSource = suppliers;
            }
        }

        private void Search(object sender, EventArgs e)
        {
            var searchText = (TBSearch.Text ?? "").Trim().ToLower();

            var selectedCategory = CBShoeCategory.SelectedItem as ShoeCategories;
            var selectedName = CBShoeName.SelectedItem as ShoeNames;
            var selectedMaker = CBMaker.SelectedItem as Makers;
            var selectedSupplier = CBSupplier.SelectedItem as Suppliers;


            using (var db = new YPEntities())
            {
                if (!IsLoaded) return;

                var q = db.Shoes
                    .Include(s => s.ShoeCategories)
                    .Include(s => s.Suppliers)
                    .Include(s => s.Makers)
                    .Include(s => s.Units)
                    .Include(s => s.ShoeNames)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    q = q.Where(s =>
                        (s.ShoeNames.Name ?? "").ToLower().Contains(searchText) ||
                        (s.ShoeCategories.Name ?? "").ToLower().Contains(searchText) ||
                        (s.Makers.Name ?? "").ToLower().Contains(searchText) ||
                        (s.Suppliers.Name ?? "").ToLower().Contains(searchText) ||
                        (s.Units.Name ?? "").ToLower().Contains(searchText) ||
                        (s.Description ?? "").ToLower().Contains(searchText) ||
                        s.Discount.ToString().Contains(searchText) ||
                        s.Quantity.ToString().Contains(searchText) ||
                        s.Price.ToString().Contains(searchText)
                    );
                }
                if (selectedCategory != null)
                    q = q.Where(s => s.ShoeCategories.ID == selectedCategory.ID);

                if (selectedName != null)
                    q = q.Where(s => s.ShoeNames.ID == selectedName.ID);

                if (selectedMaker != null)
                    q = q.Where(s => s.Makers.ID == selectedMaker.ID);

                if (selectedSupplier != null)
                    q = q.Where(s => s.Suppliers.ID == selectedSupplier.ID);

                int sortIndex = CBSortQuantity?.SelectedIndex ?? 0;

                if (sortIndex == 1)
                    q = q.OrderBy(x => x.Quantity);
                else if (sortIndex == 2)
                    q = q.OrderByDescending(x => x.Quantity);

                MyProductsUserControl.ShoeList.ItemsSource = q.ToList();
            }
        }

        private void ButtonReset_Click(object sender, RoutedEventArgs e)
        {
            TBSearch.Text = string.Empty;
            CBMaker.Text = string.Empty;
            CBShoeCategory.Text = string.Empty;
            CBShoeName.Text = string.Empty;
            CBSupplier.Text = string.Empty;
            UpdateShoes();
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы точно хотите удалить записи?", "Предупреждение",
                MessageBoxButton.YesNo) == MessageBoxResult.No)
            {
                return;
            }

            var selectedItems = MyProductsUserControl.ShoeList.SelectedItems;
            if (selectedItems == null || selectedItems.Count == 0)
                return;


            // путь к папке с exe
            string exePath = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string imagesPath = System.IO.Path.Combine(exePath, "images");

            var names = new List<string>();

            using (var db = new YPEntities())
            {
                foreach (Shoes item in selectedItems)
                {
                    var deleteItem = db.Shoes.Find(item.ID);
                    if (deleteItem == null)
                        continue;
                    if(deleteItem.ShoesOrders != null && deleteItem.ShoesOrders.Count > 0)
                    {
                        MessageBox.Show($"Невозможно удалить товар {deleteItem.ShoeNames.Name} - имеются связанные заказы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        continue;
                    }

                    // УДАЛЕНИЕ ФОТО
                    if (!string.IsNullOrWhiteSpace(deleteItem.Photo))
                    {
                        string photoPath = System.IO.Path.Combine(imagesPath, deleteItem.Photo);

                        if (File.Exists(photoPath))
                        {
                            try
                            {
                                File.Delete(photoPath);
                            }
                            catch
                            {
                                // если файл занят или нет прав — просто пропускаем
                            }
                        }
                    }

                    db.Shoes.Remove(deleteItem);
                }

                db.SaveChanges();
            }

            UpdateShoes();
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            if (isAdmin)
            {
                var win = new AddEditShoeWindow(null);
                win.ShowDialog();
                UpdateShoes();
            }
        }
    }
}
