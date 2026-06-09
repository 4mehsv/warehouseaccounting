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
        public AddProduct(string item)
        {
            InitializeComponent();
            if (item != null) 
            {
                var parts_of_selected_item = item.Split(" ");
                NameInputTextBox.Text = parts_of_selected_item[0].ToString();
                ArticleInputTextBox.Text = parts_of_selected_item[1].ToString();
                CategoryInputTextBox.Text = parts_of_selected_item[2].ToString();
                PriceInputTextBox.Text = parts_of_selected_item[3].ToString();
                CountInputTextBox.Text = parts_of_selected_item[4].ToString();
            }
        }

        private void SaveAddButton_Click(object sender, RoutedEventArgs e)
        {
            if (NameInputTextBox.Text != null && ArticleInputTextBox.Text != null && CategoryInputTextBox.Text != null
                && double.TryParse(PriceInputTextBox.Text, out var result_price) && result_price >= 0.01 && result_price < 999999.99
                && int.TryParse(CountInputTextBox.Text, out var result_count) && result_count > 0 && result_count <= 100000) 
            { 
                new_product = new(NameInputTextBox.Text, ArticleInputTextBox.Text, CategoryInputTextBox.Text, PriceInputTextBox.Text, CountInputTextBox.Text);
                DialogResult = true;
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
