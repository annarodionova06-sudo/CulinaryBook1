using CulinaryBook.ApplicationData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CulinaryBook.AppData
{
    internal class AppConect
    {
        public static CulinaryBookEntities Model1;
        public static int AuthorID;


        public static async Task InitYandexGPTAsync()
        {
            // Загружаем настройки
            YandexGPT.LoadSettings();

            // Проверяем подключение
            if (await YandexGPT.TestConnectionAsync())
            {
                System.Diagnostics.Debug.WriteLine("✅ YandexGPT готов!");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("⚠️ YandexGPT не настроен");
            }
        }
    }
}
