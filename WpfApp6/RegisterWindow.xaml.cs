using System.Windows;

namespace WpfApp6
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех");
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}