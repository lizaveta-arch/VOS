using System.Net.Http;
using System.Text;
using System.Windows;
using Newtonsoft.Json;

namespace VirtualEduClient
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var loginData = new { login = login, password = password };
                    var json = JsonConvert.SerializeObject(loginData);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("https://localhost:7257/api/Auth/login", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        dynamic user = JsonConvert.DeserializeObject(result);

                        if (user.role == "Студент")
                        {
                            StudentWindow studentWindow = new StudentWindow();
                            studentWindow.Show();
                            this.Close();
                        }
                        else if (user.role == "Преподаватель")
                        {
                            ReportWindow reportWindow = new ReportWindow();
                            reportWindow.Show();
                            this.Close();
                        }
                        else if (user.role == "Администратор")
                        {
                            AdminWindow adminWindow = new AdminWindow();
                            adminWindow.Show();
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка подключения к API: " + ex.Message, "Ошибка");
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