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

namespace Toys.Pages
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

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }

        /// <summary>
        ///Ищем пользователя в БД по логину и паролю.Если не нашли — выводим ошибку.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LogInBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Login.Text))
            {
                MessageHelper.ShowWarning("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(Pass.Password))
            {
                MessageHelper.ShowWarning("Введите пароль");
                return;
            }

            var log = Login.Text;
            var pas = Pass.Password;
            

            var pers = Core.context.User.FirstOrDefault(u => u.Login ==  log && u.Password == pas);

            if (pers == null)
            {
                MessageHelper.ShowError("Такого пользователя не существует");
            }
            else
            {
                UserData.curUser = pers;
                NavigationService.Navigate(new MainPage());
            }
        }
    }
}
