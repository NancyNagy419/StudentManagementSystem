using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public DateTime HireDate { get; set; }
        public OfficeAssignment? OfficeAssignment { get; set; }
    }
}
