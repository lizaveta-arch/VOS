using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows;
using Newtonsoft.Json;
using VirtualEduClient.Models; 

namespace VirtualEduClient
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            LoadGroups();
        }

        private async void LoadGroups()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetStringAsync("https://localhost:7257/api/Groups");

                    var groups = JsonConvert.DeserializeObject<List<Models.Group>>(response);

                    cmbGroup.ItemsSource = groups;
                    cmbGroup.DisplayMemberPath = "GroupName";
                    cmbGroup.SelectedValuePath = "GroupID";

                    if (groups != null && groups.Count > 0) cmbGroup.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки групп: " + ex.Message, "Ошибка");
            }
        }

        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtLogin.Text) || cmbGroup.SelectedValue == null)
            {
                MessageBox.Show("Заполните ФИО, выберите группу и введите логин!", "Внимание");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var studentData = new
                    {
                        fullName = txtFullName.Text.Trim(),
                        groupID = cmbGroup.SelectedValue,
                        email = txtEmail.Text.Trim(),
                        login = txtLogin.Text.Trim(),
                        password = txtPassword.Password.Trim()
                    };

                    var json = JsonConvert.SerializeObject(studentData);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("https://localhost:7257/api/Students", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех");
                        LoginWindow login = new LoginWindow();
                        login.Show();
                        this.Close();
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Ошибка при регистрации: " + error, "Ошибка");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message, "Ошибка");
            }
        }
    }
}