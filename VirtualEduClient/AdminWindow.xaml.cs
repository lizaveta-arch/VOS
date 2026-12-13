using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using VirtualEduClient.Models;

namespace VirtualEduClient
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadStudents();
        }

        private async void LoadStudents()
        {
            lblTableTitle.Text = "Управление студентами";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetStringAsync("https://localhost:7257/api/Students");
                    var students = JsonConvert.DeserializeObject<List<Student>>(response);

                    MainDataGrid.Columns.Clear();
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new Binding("StudentID"), Width = 50, IsReadOnly = true });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ФИО", Binding = new Binding("FullName"), Width = 250 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Группа", Binding = new Binding("GroupID"), Width = 100 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Email", Binding = new Binding("Email"), Width = 200 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Логин", Binding = new Binding("Login"), Width = 120 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Пароль", Binding = new Binding("Password"), Width = 100 });

                    MainDataGrid.ItemsSource = students;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private async void LoadTeachers()
        {
            lblTableTitle.Text = "Управление преподавателями";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetStringAsync("https://localhost:7257/api/Teachers");
                    var teachers = JsonConvert.DeserializeObject<List<Teacher>>(response);

                    MainDataGrid.Columns.Clear();
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new Binding("TeacherID"), Width = 50, IsReadOnly = true });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ФИО", Binding = new Binding("FullName"), Width = 250 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Email", Binding = new Binding("Email"), Width = 200 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Логин", Binding = new Binding("Login"), Width = 120 });

                    MainDataGrid.ItemsSource = teachers;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private async void LoadCourses()
        {
            lblTableTitle.Text = "Управление курсами";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetStringAsync("https://localhost:7257/api/Courses");
                    var courses = JsonConvert.DeserializeObject<List<Course>>(response);

                    MainDataGrid.Columns.Clear();
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new Binding("CourseID"), Width = 50, IsReadOnly = true });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Название", Binding = new Binding("Title"), Width = 250 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Часы", Binding = new Binding("Hours"), Width = 80 });
                    MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Статус", Binding = new Binding("Status"), Width = 100 });

                    MainDataGrid.ItemsSource = courses;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnTabStudents_Click(object sender, RoutedEventArgs e) { LoadStudents(); }
        private void btnTabTeachers_Click(object sender, RoutedEventArgs e) { LoadTeachers(); }
        private void btnTabCourses_Click(object sender, RoutedEventArgs e) { LoadCourses(); }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (lblTableTitle.Text.Contains("студентами")) LoadStudents();
            else if (lblTableTitle.Text.Contains("преподавателями")) LoadTeachers();
            else LoadCourses();
        }

        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    if (lblTableTitle.Text.Contains("студентами"))
                    {
                        var newStudent = new { fullName = "Новый студент", groupID = 1, email = "", login = "", password = "12345" };
                        var content = new StringContent(JsonConvert.SerializeObject(newStudent), Encoding.UTF8, "application/json");
                        await client.PostAsync("https://localhost:7257/api/Students", content);
                        LoadStudents();
                    }
                    else if (lblTableTitle.Text.Contains("преподавателями"))
                    {
                        var newTeacher = new { fullName = "Новый преподаватель", email = "", login = "" };
                        var content = new StringContent(JsonConvert.SerializeObject(newTeacher), Encoding.UTF8, "application/json");
                        await client.PostAsync("https://localhost:7257/api/Teachers", content);
                        LoadTeachers();
                    }
                    else if (lblTableTitle.Text.Contains("курсами"))
                    {
                        var newCourse = new { title = "Новый курс", teacherID = 1, description = "", hours = 1, startDate = DateTime.Now, status = "Открыт" };
                        var content = new StringContent(JsonConvert.SerializeObject(newCourse), Encoding.UTF8, "application/json");
                        await client.PostAsync("https://localhost:7257/api/Courses", content);
                        LoadCourses();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка");
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    if (lblTableTitle.Text.Contains("студентами"))
                    {
                        var students = MainDataGrid.ItemsSource as List<Student>;
                        if (students != null)
                            foreach (var s in students)
                            {
                                var content = new StringContent(JsonConvert.SerializeObject(s), Encoding.UTF8, "application/json");
                                await client.PutAsync($"https://localhost:7257/api/Students/{s.StudentID}", content);
                            }
                        LoadStudents();
                    }
                    else if (lblTableTitle.Text.Contains("преподавателями"))
                    {
                        var teachers = MainDataGrid.ItemsSource as List<Teacher>;
                        if (teachers != null)
                            foreach (var t in teachers)
                            {
                                var content = new StringContent(JsonConvert.SerializeObject(t), Encoding.UTF8, "application/json");
                                await client.PutAsync($"https://localhost:7257/api/Teachers/{t.TeacherID}", content);
                            }
                        LoadTeachers();
                    }
                    else if (lblTableTitle.Text.Contains("курсами"))
                    {
                        var courses = MainDataGrid.ItemsSource as List<Course>;
                        if (courses != null)
                            foreach (var c in courses)
                            {
                                var content = new StringContent(JsonConvert.SerializeObject(c), Encoding.UTF8, "application/json");
                                await client.PutAsync($"https://localhost:7257/api/Courses/{c.CourseID}", content);
                            }
                        LoadCourses();
                    }
                    MessageBox.Show("Изменения успешно сохранены!", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка");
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