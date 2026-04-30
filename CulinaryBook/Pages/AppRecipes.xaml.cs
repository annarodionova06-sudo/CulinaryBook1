using CulinaryBook.AppData;
using CulinaryBook.ApplicationData;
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
    /// Логика взаимодействия для AppRecipes.xaml
    /// </summary>
    public partial class AppRecipes : Page
    {
        public Recipes recipes = new Recipes();
        public AppRecipes(Recipes recipe)
        {
            InitializeComponent();
            Fill();
            if(recipe != null) 
            {
                recipes = recipe;
            }
            DataContext = recipes;
        }
        public void Fill()
        {
            var category = AppConect.Model1.Categories;
            cmbCategory.Items.Add("Категория");
            foreach (var item in category)
            {
                cmbCategory.Items.Add(item.CategoryName);
            }
            cmbCategory.SelectedIndex = 0;
            var authors = AppConect.Model1.Authors;
            cmbAuthor.Items.Add("Авторы");
            foreach (var item in authors)
            {
                cmbAuthor.Items.Add(item.AuthorName);
            }
            cmbAuthor.SelectedIndex = 0;
        }
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppFrame.FrameMain.GoBack();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrWhiteSpace(recipes.RecipeName))
            {
                sb.AppendLine("Добавьте название!\n");
            }
            if (sb.Length > 0)
            {
                MessageBox.Show(sb.ToString());
            }
            else
            {
                string messag = "Изменения сохранены!";
                if (recipes.RecipeID == 0)
                {
                    recipes.CategoryID = AppData.AppConect.Model1.Categories.FirstOrDefault(x => x.CategoryName == cmbCategory.Text).CategoryID;
                    recipes.AuthorID = AppData.AppConect.Model1.Authors.FirstOrDefault(x => x.AuthorName == cmbAuthor.Text).AuthorID;
                    
                    AppConect.Model1.Recipes.Add(recipes);
                    messag = "Запись добавлена";
                }
                try
                {
                    AppConect.Model1.SaveChanges();
                    MessageBox.Show(messag);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            AppFrame.FrameMain.Navigate(new PageTask1());
        }

        private async void btnImproveDescription_Click(object sender, RoutedEventArgs e)
        {
            {
                if (string.IsNullOrWhiteSpace(recipes.Description))
                {
                    MessageBox.Show("Сначала напиши описание!");
                    return;
                }

                try
                {
                    // Показываем, что работаем
                    var btn = sender as Button;
                    btn.Content = "⏳ Колдуем...";
                    btn.IsEnabled = false;

                    // ✨ ВОЛШЕБСТВО - 1 СТРОКА!
                    var improved = await YandexGPT.ImproveDescriptionAsync(recipes.Description);

                    // Применяем улучшение
                    recipes.Description = improved;

                    // Обновляем UI
                    btn.Content = "✨ Улучшить описание магией";
                    btn.IsEnabled = true;

                    MessageBox.Show("Описание улучшено! ✨");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private async void Button_Click_2(object sender, RoutedEventArgs e)
        {
            {
                if (string.IsNullOrWhiteSpace(recipes.Description))
                {
                    MessageBox.Show("Сначала напиши описание!");
                    return;
                }

                try
                {
                    // Показываем, что работаем
                    var btn = sender as Button;
                    btn.Content = "⏳ Колдуем...";
                    btn.IsEnabled = false;

                    // ✨ ВОЛШЕБСТВО - 1 СТРОКА!
                    var improved = await YandexGPT.ImproveDescriptionAsync(recipes.Description);

                    // Применяем улучшение
                    recipes.Description = improved;

                    // Обновляем UI
                    btn.Content = "✨ Улучшить описание магией";
                    btn.IsEnabled = true;

                    MessageBox.Show("Описание улучшено! ✨");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private async void Button_Click_3(object sender, RoutedEventArgs e)
        {
            try
            {
                // Показываем, что работаем 
                var btn = sender as Button;
                btn.Content = "⏳ Колдуем...";
                btn.IsEnabled = false;
                // ✨ ВОЛШЕБСТВО - 1 СТРОКА! 
                var improved = await YandexGPT.GenerateRecipeAsync("gg");
                // Применяем улучшение 
                recipes.Description = improved;
                // Обновляем UI 
                btn.Content = "✨ Написать рецепт магией";
                btn.IsEnabled = true;
                MessageBox.Show("Рецепт написано! ✨");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
