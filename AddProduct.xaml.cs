using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace warehouseaccounting
{
    /// <summary>
    /// Логика взаимодействия для AddProduct.xaml
    /// </summary>
    public partial class AddProduct : Window
    {
        public Product new_product { get; set; }
        public int selected_index = 0;

        public AddProduct(Product product, int index)
        {
            InitializeComponent();
            if (product != null) 
            {
                selected_index = index;
                NameInputTextBox.Text = product.Name;
                ArticleInputTextBox.Text = product.Article;
                CategoryInputTextBox.Text = product.Category;
                PriceInputTextBox.Text = product.Price;
                CountInputTextBox.Text = product.Count.ToString();
            }
        }

        private void SaveAddButton_Click(object sender, RoutedEventArgs e)
        {
            bool bool_name = double.TryParse(NameInputTextBox.Text, out var result_name);
            bool bool_category = double.TryParse(CategoryInputTextBox.Text,out var result_category);
            if (NameInputTextBox.Text != null && bool_name != true && bool_category != true && ArticleInputTextBox.Text != null && CategoryInputTextBox.Text != null
                && double.TryParse(PriceInputTextBox.Text, out var result_price) && result_price >= 0.01 && result_price < 999999.99
                && int.TryParse(CountInputTextBox.Text, out var result_count) && result_count > 0 && result_count <= 100000) 
            { 
                new_product = new(selected_index, NameInputTextBox.Text, ArticleInputTextBox.Text, CategoryInputTextBox.Text, PriceInputTextBox.Text, Convert.ToInt32(CountInputTextBox.Text));
                Close();
            }
            else 
            { 
                MessageBox.Show("Некорректный ввод данных!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelAddButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
