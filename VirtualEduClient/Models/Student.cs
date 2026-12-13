namespace VirtualEduClient.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string? FullName { get; set; }
        public int GroupID { get; set; }
        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; } 
    }
}