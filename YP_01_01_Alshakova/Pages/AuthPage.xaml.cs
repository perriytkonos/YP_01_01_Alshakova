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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void ButtonAuth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var login = UserLogin.Text;
                var password = UserPassword.Password;

                using (var db = new YPEntities())
                {
                    var user = db.Users.Include(u => u.Roles).AsNoTracking().FirstOrDefault(u => u.Login == login && u.Password == password);
                    if(user == null)
                    {
                        MessageBox.Show("Пользователь не найден!");
                        return;
                    }
                    else
                    {
                        var FIO = user.FIO;
                        var role = user.Roles.Name;
                        MessageBox.Show("Здравствуйте, " + FIO + "!");
                        var main = App.Current.MainWindow as MainWindow;
                        main.TBUserName.Text = FIO;
                        UserSession.user = user;
                        switch (role)
                        {
                            case "Авторизированный клиент":
                                {
                                    main.MainFrame.Navigate(new ClientPage());
                                    break;
                                }
                            case "Администратор":
                                {
                                    main.MainFrame.Navigate(new AdminPage());
                                    break;
                                }
                            case "Менеджер":
                                {
                                    main.MainFrame.Navigate(new ManagerPage());
                                    break;
                                }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось войти:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestPage());
        }
    }
}
