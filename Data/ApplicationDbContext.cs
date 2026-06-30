using Microsoft.EntityFrameworkCore;
using STUDENT_MARKS_MANAGMENT_SYSTEM.Models;

namespace STUDENT_MARKS_MANAGMENT_SYSTEM.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Student> Students { get; set; }

        public DbSet<Marks> Marks { get; set; }
    }
}