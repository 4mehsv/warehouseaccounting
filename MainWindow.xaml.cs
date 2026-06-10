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
            AddProduct addproductwindow = new AddProduct(null, 0);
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
                if (result.Name == item_parts[1] && result.Article == item_parts[2])
                {
                    int old_count = Convert.ToInt32(item_parts[5]);
                    int new_count = old_count + Convert.ToInt32(result.Count);
                    result.Count = new_count;
                    result.Id = i + 1;
                    ProductsList.Items[i] = result;
                    isOld = true;
                    break;
                }
            }
            if (isOld == false)
            {
                result.Id = ProductsList.Items.Count + 1;
                ProductsList.Items.Add(result);
            }
        }        
        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult remove_result = MessageBox.Show($"Вы уверены, что хотите удалить {ProductsList.SelectedItem}?", "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (MessageBoxResult.Yes == remove_result)
            {
                ProductsList.Items.Remove(ProductsList.SelectedItem);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if(ProductsList.SelectedItem != null) 
            {
                int selected_index = ProductsList.SelectedIndex;
                Product selected_item = (Product)ProductsList.SelectedItem;
                AddProduct editproductwindow = new AddProduct(selected_item, selected_index);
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
            var result_index = editproductwindow.selected_index;
            ProductsList.Items[result_index] = result;
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            ProductsList.Items.Refresh();
        }

        private void UpdateSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            SuppliersList.Items.Refresh();
        }

        private void EditSupplierButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult remove_result = MessageBox.Show($"Вы уверены, что хотите удалить {SuppliersList.SelectedItem}?", "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (MessageBoxResult.Yes == remove_result)
            {
                SuppliersList.Items.Remove(SuppliersList.SelectedItem);
            }
        }

        private void AddSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            AddSupplier addpsupplierwindow = new AddSupplier(null, 0);
            addpsupplierwindow.Closing += AddSupplierWin_Closing;
            addpsupplierwindow.ShowDialog();
        }
        private void AddSupplierWin_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            AddSupplier addsupplierwindow = sender as AddSupplier;
            var result1 = addsupplierwindow.new_supplier;
            bool isOld = false;
            for (int i = 0; i < SuppliersList.Items.Count; i++)
            {
                var item = SuppliersList.Items[i].ToString();
                var item_parts = item.Split(" ");
                if (result1.Title == item_parts[1] && result1.INN == item_parts[2])
                {
                    MessageBox.Show("Данный поставщик уже имеется в списке!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
                }
            }
            if (isOld == false)
            {
                result1.Id = SuppliersList.Items.Count + 1;
                SuppliersList.Items.Add(result1);
            }
        }
    }
}