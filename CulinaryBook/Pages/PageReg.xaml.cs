using CulinaryBook.AppData;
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

namespace CulinaryBook.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageReg.xaml
    /// </summary>
    public partial class PageReg : Page
    {
        public PageReg()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppFrame.FrameMain.GoBack();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (AppData.AppConect.Model1.Authors.Count(x => x.Login == txtLogin.Text) > 0)
                {
                    MessageBox.Show("Пользователь с таким логиным есть!", "Уведомление",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (String.IsNullOrEmpty(txtLogin.Text) || String.IsNullOrEmpty(txtName.Text) ||
                        String.IsNullOrEmpty(pswPass.Password) || String.IsNullOrWhiteSpace(pswPass.Password) ||
                        String.IsNullOrWhiteSpace(txtName.Text) || String.IsNullOrWhiteSpace(txtLogin.Text))
                {
                    MessageBox.Show("Не заполнены все поля!", "Уведомление",
                       MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                Authors userObj = new Authors()
                {
                    Login = txtLogin.Text,
                    AuthorName = txtName.Text,
                    Password = pswPass.Password,
                    BirtDay = dB.SelectedDate.Value,
                    Stage = int.Parse(stag.Text),
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text
                };
                AppConect.Model1.Authors.Add(userObj);
                AppConect.Model1.SaveChanges();
                MessageBox.Show("Данные успешно добавлены!", "Уведомление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                AppData.AppFrame.FrameMain.GoBack();
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении данных!", "Уведомление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void pswPass1_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (pswPass.Password != pswPass1.Password)
            {
                btnReg.IsEnabled = false;
                pswPass1.Background = Brushes.LightCoral;
                pswPass1.BorderBrush = Brushes.Red;
            }
            else
            { 
                btnReg.IsEnabled = true;
                pswPass1.Background = Brushes.LightGreen;
                pswPass1.BorderBrush = Brushes.Green;
            }
        }

        
    }
}
