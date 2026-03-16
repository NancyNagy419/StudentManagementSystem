using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
       
        public int StudentId { get; set; }
        public Student? student { get; set; }

        public int CourseId { get; set; }
        public Course? course { get; set; }
    }
}
