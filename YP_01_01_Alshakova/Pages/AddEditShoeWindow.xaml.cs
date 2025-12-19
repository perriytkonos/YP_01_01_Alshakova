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
using System.Windows.Shapes;
using YP_01_01_Alshakova.Database;
using System.Data.Entity;
using System.IO;
using Microsoft.Win32;
using System.Windows.Navigation;

namespace YP_01_01_Alshakova.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditShoeWindow.xaml
    /// </summary>
    public partial class AddEditShoeWindow : Window
    {
        private BitmapImage _image = null;
        private int _shoeID = -1;
        public AddEditShoeWindow(Shoes _shoe)
        {
            InitializeComponent();
            SetDefaultImage();
            using (var db = new YPEntities())
            {
                sSupplier.ItemsSource = (db.Suppliers.ToList());
                SName.ItemsSource = (db.ShoeNames.ToList());
                sMaker.ItemsSource = (db.Makers.ToList());
                sCategory.ItemsSource = (db.ShoeCategories.ToList());

                if(_shoe != null)
                {
                    _shoeID = _shoe.ID;
                    var shoe = db.Shoes
                        .Include(s => s.ShoeNames)
                        .Include(s => s.ShoeCategories)
                        .Include(s => s.Makers)
                        .Include(s => s.Suppliers).FirstOrDefault(s => s.ID == _shoe.ID);

                    sSupplier.SelectedItem = shoe.Suppliers;
                    sMaker.SelectedItem = shoe.Makers;
                    SName.SelectedItem = shoe.ShoeNames;
                    sCategory.SelectedItem = shoe.ShoeCategories;
                    sPrice.Text = shoe.Price.ToString();
                    sArticle.Text = shoe.Article;
                    sDescription.Text = shoe.Description;
                    sDiscount.Text = shoe.Discount.ToString();
                    sQuantity.Text = shoe.Quantity.ToString();

                    // Фотография
                    if(shoe.Photo != null)
                    {
                        var curDir = Environment.CurrentDirectory;
                        var path = System.IO.Path.Combine(curDir, "images", shoe.Photo);
                        var bitmap = new BitmapImage(new Uri(path));
                        sImage.Source = bitmap;
                    }
                }
            }
            if (_shoeID == -1) this.Title = "Добавление обуви";
            else Title = this.Title = "Редактирование обуви";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (var db = new YPEntities())
                {
                    Shoes shoe;

                    if (_shoeID != -1) // редактирование
                        shoe = db.Shoes.Include(s => s.Units).FirstOrDefault(s => s.ID == _shoeID);
                    else               // добавление
                        shoe = new Shoes();

                    shoe.ShoeCategories = db.ShoeCategories.Find(((ShoeCategories)sCategory.SelectedItem).ID);
                    shoe.ShoeNames = db.ShoeNames.Find(((ShoeNames)SName.SelectedItem).ID);
                    shoe.Suppliers = db.Suppliers.Find(((Suppliers)sSupplier.SelectedItem).ID);
                    shoe.Makers = db.Makers.Find(((Makers)sMaker.SelectedItem).ID);

                    shoe.Article = sArticle.Text;
                    shoe.Description = sDescription.Text;
                    shoe.Price = int.Parse(sPrice.Text);
                    shoe.Discount = int.Parse(sDiscount.Text);
                    shoe.Quantity = int.Parse(sQuantity.Text);

                    shoe.Units = db.Units.FirstOrDefault();
                    if (shoe.Units == null) { MessageBox.Show("В Units нет записей"); return; }

                    shoe.Photo = SaveAndGetImageName();

                    if (_shoeID == -1)
                        db.Shoes.Add(shoe);
                    db.SaveChanges();
                    if(_shoeID == -1)
                    {
                        MessageBox.Show("Запись успешно добавлена!", "Успех", MessageBoxButton.OK);
                    }
                    else
                    {
                        MessageBox.Show("Запись успешно изменена!", "Успех", MessageBoxButton.OK);
                    }
                    Close();
                }
            }
            catch (Exception ex)
            {
                    MessageBox.Show("Не удалось добавить товар: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string SaveAndGetImageName()
        {
            if(_image == null)
            {
                return null;
            }
            var fileName = Guid.NewGuid().ToString() + ".png";
            var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images",fileName);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(_image));
            using (var fs = new FileStream(path, FileMode.Create))
            {
                encoder.Save(fs);
            }
            return fileName;
        }
        private bool ValidateFields()
        {
            var err = new StringBuilder();
            if (SName.SelectedItem == null) err.AppendLine("- Имя не указано;");
            if (sCategory.SelectedItem == null) err.AppendLine("- Категория не указана;");
            if (sMaker.SelectedItem == null) err.AppendLine("- Производитель не указан;");
            if (sSupplier.SelectedItem == null) err.AppendLine("- Поставщик не указан;");
            if (string.IsNullOrWhiteSpace(sArticle.Text)) err.AppendLine("- Артикул не указан;");
            if (string.IsNullOrWhiteSpace(sDescription.Text)) err.AppendLine("- Описание не указано;");
            // Цена
            var price = sPrice.Text;
            if (string.IsNullOrWhiteSpace(price)) err.AppendLine("- Цена не указана;");
            else
            {
                if (int.TryParse(price, out int res))
                {
                    if (res < 0) err.AppendLine("- Цена не может быть меньше 0;");
                }
                else err.AppendLine("- Цена не число;");
            }

            // Скидка
            var disc = sDiscount.Text;
            if (string.IsNullOrWhiteSpace(disc)) err.AppendLine("- Скидка не указана;");
            else
            {
                if (int.TryParse(disc, out int res))
                {
                    if (res < 0 || res > 100) err.AppendLine("- Скидка не может быть меньше 0 или больше 100;");
                }
                else err.AppendLine("- Скидка не число;");
            }

            if(err.Length > 0)
            {
                MessageBox.Show("Поля заполнены неправильно:\n" + err.ToString());
                return false;
            }
            return true;
        }
        private void SetDefaultImage()
        {
            var path = System.IO.Path.Combine(Environment.CurrentDirectory, "images", "picture.png");
            if (File.Exists(path))
            {
                sImage.Source = new BitmapImage(new Uri(path));
            }
        }
        private void SetImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog()
            {
                Title = "Выбор фотографии",
                Filter = "Изображения (*.png;*.jpg)|*.png;*.jpg|Все файлы (*.*)|*.*"
            };
            if(dlg.ShowDialog() == true)
            {
                try
                {
                    var img = new BitmapImage(new Uri(dlg.FileName));
                    if (img.Height < 200 || img.Width < 300) throw new Exception("Размер изображение должен быть не меньше 300x200");
                    sImage.Source = img;
                    _image = img;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось установить изображение: " + ex, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
