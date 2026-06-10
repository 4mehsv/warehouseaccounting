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
    /// Логика взаимодействия для AddSupplier.xaml
    /// </summary>
    public partial class AddSupplier : Window
    {
        public Supplier new_supplier { get; set; }
        public int selected_index = 0;

        public AddSupplier(Supplier supplier, int index)
        {
            InitializeComponent();
            if (supplier != null)
            {
                selected_index = index;
                TitleInputTextBox.Text = supplier.Title;
                INNInputTextBox.Text = supplier.INN;
                PersonInputTextBox.Text = supplier.Person;
                NumberInputTextBox.Text = supplier.Number;
            }
        }

        private void SaveSupplierAddButton_Click(object sender, RoutedEventArgs e)
        {
            bool bool_name = double.TryParse(TitleInputTextBox.Text, out var result_name);
            if (TitleInputTextBox.Text != null && bool_name != true && INNInputTextBox.Text != null && PersonInputTextBox.Text != null 
                && NumberInputTextBox.Text != null)
                {
                    bool char_INN_true = INNInputTextBox.Text.Any(_char => !char.IsDigit(_char));
                    bool digit_Person_true = PersonInputTextBox.Text.Any(_digit => char.IsLetter(_digit));
                    bool char_Number_true = NumberInputTextBox.Text.Any(_char1 => !char.IsDigit(_char1));
                if (TitleInputTextBox.Text.Length > 40)
                {
                    MessageBox.Show("Слишком длинное название!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (char_INN_true == true)
                {
                    MessageBox.Show("Некорректный ввод ИНН!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (digit_Person_true != true)
                {
                    MessageBox.Show("Некорректный ввод ФИО!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (char_Number_true == true || NumberInputTextBox.Text.Length > 11) 
                {
                    MessageBox.Show("Некорректный вод номера!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    new_supplier = new(selected_index, TitleInputTextBox.Text, INNInputTextBox.Text, PersonInputTextBox.Text,"+" + NumberInputTextBox.Text);
                    Close();
                }                 
            }
            else
            {
                MessageBox.Show("Заполните пустые поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelSupplierAddButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
