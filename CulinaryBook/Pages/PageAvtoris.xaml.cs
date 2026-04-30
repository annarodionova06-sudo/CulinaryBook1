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

namespace CulinaryBook.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageAvtoris.xaml
    /// </summary>
    public partial class PageAvtoris : Page
    {
        public PageAvtoris()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userObj = AppData.AppConect.Model1.Authors.FirstOrDefault(x =>
                x.Login == txtLogin.Text && x.Password == txtPassword.Password);
                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Здравствуйте, Автор " + userObj.AuthorName + "!",
                        "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    AppData.AppFrame.FrameMain.Navigate(new Pages.PageTask1());
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Ошибка" + ex.Message.ToString(), "Критическая ошибка приложения", MessageBoxButton.OK);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            AppData.AppFrame.FrameMain.Navigate(new Pages.PageReg());
        }
    }
}
