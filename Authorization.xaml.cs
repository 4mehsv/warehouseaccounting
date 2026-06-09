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
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        public Authorization()
        {
            InitializeComponent();
        }

        //Метод кнопки "Войти"
        private void OkButtonAuthorization_Click(object sender, RoutedEventArgs e)
        {
            Admin admin = new Admin();
            if (PasswordInputBox.Password == admin.Password && LoginInputBox.Text == admin.Username) 
            {
                MainWindow mainwindow = new MainWindow();
                mainwindow.Show();
                Close();
            }
            else 
            { 
                MessageBox.Show("Неправильный логин или пароль!", "Предупреждение!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Метод кнопки "Выход"
        private void CancelButtonAthorization_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult exit_result = MessageBox.Show("Вы уверены, что хотите выйти?", "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (exit_result == MessageBoxResult.Yes) 
            {
                Application.Current.Shutdown();
            }
        }
    }
}
