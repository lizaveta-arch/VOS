using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;
using VirtualEduClient.Models;

namespace VirtualEduClient
{
    public partial class StudentWindow : Window
    {
        private readonly string apiCoursesUrl = "https://localhost:7257/api/Courses";
        private readonly string apiEnrollUrl = "https://localhost:7257/api/Enrollments";

        public StudentWindow()
        {
            InitializeComponent();
            LoadCourses("");
        }

        private async void LoadCourses(string searchQuery)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = apiCoursesUrl;
                    if (!string.IsNullOrEmpty(searchQuery))
                        url += $"?search={searchQuery}";

                    var response = await client.GetStringAsync(url);
                    var courses = JsonConvert.DeserializeObject<List<Course>>(response);
                    CoursesDataGrid.ItemsSource = courses;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка API: " + ex.Message, "Ошибка");
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadCourses(txtSearch.Text);
        }

        private async void btnEnroll_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var course = button?.DataContext as Course;
            if (course == null) return;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var requestData = new { courseId = course.CourseID, studentId = 1 };
                    var json = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(apiEnrollUrl, content);

                    if (response.IsSuccessStatusCode)
                        MessageBox.Show($"Вы успешно записаны на курс: {course.Title}", "Успех");
                    else
                        MessageBox.Show("Не удалось записаться. Возможно, вы уже записаны на этот курс.", "Внимание");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при записи: " + ex.Message, "Ошибка");
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}