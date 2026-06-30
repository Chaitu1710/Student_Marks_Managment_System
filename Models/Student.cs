using Student_Marks_Managment_System.Models;
using System.ComponentModel.DataAnnotations;

namespace STUDENT_MARKS_MANAGMENT_SYSTEM.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }


        [Required]
        public string RollNo { get; set; } = "";

        [Required]
        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        [Required]
        public string Department { get; set; } = "";


        [Range(1, 8)]

        public int Semester { get; set; }


        // relationship
        public ICollection<Marks> Marks { get; set; } = new List<Marks>();
    }
}
