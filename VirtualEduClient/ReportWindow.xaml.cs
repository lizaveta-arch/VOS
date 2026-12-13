using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows;
using Newtonsoft.Json;

namespace VirtualEduClient
{
    public partial class ReportWindow : Window
    {
        private List<ReportItem>? _allReportData;

        public ReportWindow()
        {
            InitializeComponent();
            LoadReport();
        }

        private async void LoadReport()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetStringAsync("https://localhost:7257/api/Reports/performance");
                    _allReportData = JsonConvert.DeserializeObject<List<ReportItem>>(response);
                    ReportDataGrid.ItemsSource = _allReportData;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчета: " + ex.Message, "Ошибка");
            }
        }

        private void btnFormReport_Click(object sender, RoutedEventArgs e)
        {
            if (_allReportData == null) return;

            string? selectedCourse = (cmbCourseFilter.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(selectedCourse) || selectedCourse == "Все курсы")
            {
                ReportDataGrid.ItemsSource = _allReportData;
            }
            else
            {
                var filteredData = _allReportData.Where(x => x.CourseName == selectedCourse).ToList();
                ReportDataGrid.ItemsSource = filteredData;
            }
        }

        private async void btnSaveScores_Click(object sender, RoutedEventArgs e)
        {
            var currentData = ReportDataGrid.ItemsSource as List<ReportItem>;
            if (currentData == null) return;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    foreach (var item in currentData)
                    {
                        var updateData = new { ResultID = item.ResultID, NewScore = item.Score };
                        var json = JsonConvert.SerializeObject(updateData);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        await client.PutAsync("https://localhost:7257/api/Reports/update-score", content);
                    }
                    MessageBox.Show("Оценки успешно сохранены в базу данных!", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
    public class ReportItem
    {
        public int ResultID { get; set; }
        public string? CourseName { get; set; }
        public string? StudentName { get; set; }
        public string? TaskName { get; set; }
        public int Score { get; set; }
        public DateTime Date { get; set; }
    }
}