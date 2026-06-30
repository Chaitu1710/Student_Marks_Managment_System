using Microsoft.AspNetCore.Mvc;
using STUDENT_MARKS_MANAGMENT_SYSTEM.Data;

namespace STUDENT_MARKS_MANAGMENT_SYSTEM.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext _context;


        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }



        public IActionResult Index()
        {

            var totalStudents = _context.Students.Count();


            var totalMarks = _context.Marks.Count();



            var passedStudents = _context.Marks
                .AsEnumerable()
                .Count(m => m.Result() == "PASS");



            var failedStudents = _context.Marks
                .AsEnumerable()
                .Count(m => m.Result() == "FAIL");



            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalMarks = totalMarks;
            ViewBag.Passed = passedStudents;
            ViewBag.Failed = failedStudents;

            ViewBag.PassCount = passedStudents;
            ViewBag.FailCount = failedStudents;


            return View();
        }

    }
}