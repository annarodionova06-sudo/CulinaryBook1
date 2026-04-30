using CulinaryBook.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

namespace CulinaryBook
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppData.AppConect.Model1 = new AppData.CulinaryBookEntities();
            AppData.AppFrame.FrameMain = FrameName1;
            FrameName1.Navigate(new Pages.PageAvtoris());
            InitializeDatabaseConnection();

            // 2. Навигация
            SetupNavigationSystem();

            // 3. 🆕 YANDEXGPT - ОДНА СТРОКА!
            _ = AppConect.InitYandexGPTAsync();

            // 4. Авторизация
            LoadAuthorizationPage();
        }
        private void InitializeDatabaseConnection()
        {
            try
            {
                // Создаем экземпляр контекста базы данных 
                AppData.AppConect.Model1 = new AppData.CulinaryBookEntities();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Не удалось подключиться к волшебной базе данных:\n{ex.Message}", "Магическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary> 
        /// 🔮 Настройка системы навигации 
        /// </summary> 
        private void SetupNavigationSystem()
        {
            // Инициализируем статический класс для работы с фреймом 
            AppData.AppFrame.FrameMain = FrameName1;
        }
        /// <summary> 
        /// 🚪 Загрузка страницы авторизации 
        /// </summary> 
        private void LoadAuthorizationPage()
        {
            // Создаем страницу авторизации 
            FrameName1.Navigate(new Pages.PageAvtoris());
        }
    }
}
