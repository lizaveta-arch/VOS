using System.Windows;

namespace WpfApp6
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            // Простейшая имитация проверки (в реальности нужно стучаться к API)
            if (login == "admin" && password == "12345")
            {
                ReportWindow reportWindow = new ReportWindow(); // Преподаватель/Админ
                reportWindow.Show();
                this.Close();
            }
            else if (login == "ivanov" && password == "12345")
            {
                StudentWindow studentWindow = new StudentWindow(); // Студент
                studentWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!\n\nИспользуйте:\nСтудент: ivanov / 12345\nПрепод: admin / 12345", "Ошибка");
            }
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow regWindow = new RegisterWindow();
            regWindow.Show();
            this.Close();
        }
    }
}