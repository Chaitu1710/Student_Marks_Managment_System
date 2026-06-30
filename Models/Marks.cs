using System.ComponentModel.DataAnnotations;

namespace STUDENT_MARKS_MANAGMENT_SYSTEM.Models
{
    public class Marks
    {

        [Key]
        public int MarkId { get; set; }


        [Required]
        public string Subject { get; set; }



        [Range(0, 100)]
        public int MidSem { get; set; }



        [Range(0, 100)]
        public int FinalExam { get; set; }



        [Range(0, 100)]
        public int Assignment { get; set; }



        [Range(0, 100)]
        public int Practical { get; set; }



        public double AverageMarks()
        {
            return (MidSem + FinalExam +
                    Assignment + Practical) / 4.0;
        }



        public string Result()
        {
            return AverageMarks() >= 40
                ? "PASS"
                : "FAIL";
        }



        public int StudentId { get; set; }


        public Student? Student { get; set; }

    }
}