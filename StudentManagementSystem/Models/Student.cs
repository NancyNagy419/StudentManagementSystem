using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [MinLength(3, ErrorMessage = "Length of name must be > 3 characters")]
        [MaxLength(20, ErrorMessage = "Length of name must be < 20 characters")]
        [Required]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        public string? PhotoPath { get; set; }

        [ForeignKey("Department")]
        public int DepartmentID { get; set; }

        public Department? Department { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }
    }
}
