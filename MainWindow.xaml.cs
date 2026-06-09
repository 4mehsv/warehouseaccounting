using System.Text;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Xps.Serialization;

namespace warehouseaccounting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {   
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddProduct addproductwindow = new AddProduct(null);
            addproductwindow.Closing += AddWin_Closing;
            addproductwindow.ShowDialog();
        }
        private void AddWin_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            AddProduct addproductwindow = sender as AddProduct;
            var result = addproductwindow.new_product;
            bool isOld = false;
            for (int i = 0; i < ProductsList.Items.Count; i++) 
            {
                var item = ProductsList.Items[i].ToString();
                var item_parts = item.Split(" ");
                if (result.Name == item_parts[0] && result.Article == item_parts[1])
                {
                    int old_count = Convert.ToInt32(item_parts[4]);
                    int new_count = old_count + Convert.ToInt32(result.Count);
                    ProductsList.Items[i] = $"{item_parts[0]} {item_parts[1]} {item_parts[2]} {item_parts[3]} {new_count}";
                    isOld = true;
                    break;
                }
            }
            if (isOld == false) 
            {
                ProductsList.Items.Add(result);

            }
        }
        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            ProductsList.Items.Remove(ProductsList.SelectedItem);

        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if(ProductsList.SelectedItem != null) 
            {
                string selected_item = ProductsList.SelectedItems.ToString();
                AddProduct editproductwindow = new AddProduct(selected_item);
                editproductwindow.Closing += EditWin_Closing;
                editproductwindow.ShowDialog();
            }
            else 
            {
                MessageBox.Show("Товар не выбран!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
        }
        private void EditWin_Closing(object sender, System.ComponentModel.CancelEventArgs e) 
        {
            AddProduct editproductwindow = sender as AddProduct;
            var result = editproductwindow.new_product;
            ProductsList.SelectedItem = $"{result.Name} {result.Article} {result.Category} {result.Price} {result.Count}";
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            ProductsList.Items.Refresh();
        }
    }
}