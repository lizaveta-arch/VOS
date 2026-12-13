using System;

namespace WpfApp6.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Hours { get; set; }
        public DateTime StartDate { get; set; }
        public string Status { get; set; }
        public Teacher Teacher { get; set; }
    }

    public class Teacher
    {
        public string FullName { get; set; }
    }
}