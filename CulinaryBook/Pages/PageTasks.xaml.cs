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
    /// Логика взаимодействия для PageTasks.xaml
    /// </summary>
    public partial class PageTasks : Page
    {
        public PageTasks()
        {
            InitializeComponent();
            UpdateProductList();
            ListProducts.ItemsSource = AppConect.Model1.Recipes.ToList();
            //ListProducts.ItemsSource = AppConect.Model1.Categories.ToList();
            List<Recipes> products = AppConect.Model1.Recipes.ToList();
            if (products.Count > 0)
            {
                tbCounter.Text = "Найдено " + products.Count + " рецептов";
            }
            else
            {
                tbCounter.Text = "Не найдено";
            }
            ListProducts.ItemsSource = products;
        }

        Recipes[] FindProduct()
        {
            var product = AppConect.Model1.Recipes.ToList();
            var productall = product;
            if (TextSearch != null)
            {
                product = product.Where(x => x.RecipeName.ToLower().Contains(TextSearch.Text.ToLower())).ToList();
            }
            if (ComboFilter.SelectedIndex > 0)
            {
                switch (ComboFilter.SelectedIndex)
                {
                    case 1:
                        product = product.Where(x => x.Categories.CategoryName == ComboFilter.Text).ToList();
                        break;
                    //case 2:
                    //    product = product.Where(x => x.CategoryID == 2).ToList();
                    //    break;
                    //case 3:
                    //    product = product.Where(x => x.CategoryID == 3).ToList();
                    //    break;
                    //case 4:
                    //    product = product.Where(x => x.CategoryID == 4).ToList();
                    //    break;
                    //case 5:
                    //    product = product.Where(x => x.CategoryID == 5).ToList();
                    //    break;
                    //case 6:
                    //    product = product.Where(x => x.CategoryID == 6).ToList();
                    //    break;
                    //case 7:
                    //    product = product.Where(x => x.CategoryID == 7).ToList();
                    //    break;


                }
            }
            if (ComboSort != null && ComboSort.SelectedIndex > 0 )
            {
                switch (ComboSort.SelectedIndex)
                {
                    case 1:
                        product = product.OrderBy(x => x.CookingTime).ToList();
                        break;
                    case 2:
                        product = product.OrderByDescending(x => x.CookingTime).ToList();
                        break;
                }
            }
            if(product.Count > 0)
                if (product.Count > 0)
                {
                    tbCounter.Text = "Найдено " + product.Count + " рецептов";
                }
                else
                {
                    tbCounter.Text = "Не найдено";
                }
            return product.ToArray();
        }
        private void UpdateProductList()
        {
            ListProducts.ItemsSource = FindProduct();
        }

        private void TextSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ListProducts.ItemsSource = FindProduct();
        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListProducts.ItemsSource = FindProduct();
        }

        private void ComboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListProducts.ItemsSource = FindProduct();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppFrame.FrameMain.Navigate(new Pages.AppRecipes(null));
        }

        private void ListProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListProducts.SelectedItem is Recipes selectedRecipe)
            {
                NavigationService.Navigate(new AppRecipes(selectedRecipe));
                ListProducts.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Выделите рецепт!");
            }
        }
    }
}
