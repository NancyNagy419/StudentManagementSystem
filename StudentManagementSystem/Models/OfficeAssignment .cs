using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class OfficeAssignment
    {
        
        [Key]
        [ForeignKey("instructor")]
        public int InstructorId { get; set; }

        public Instructor? Instructor { get; set; }
        public string Location { get; set; }
    }
}
