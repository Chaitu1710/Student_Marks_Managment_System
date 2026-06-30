using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using STUDENT_MARKS_MANAGMENT_SYSTEM.Models;
using STUDENT_MARKS_MANAGMENT_SYSTEM.Data;

namespace STUDENT_MARKS_MANAGMENT_SYSTEM.Controllers
{
    public class MarksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MarksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // INDEX
        public async Task<IActionResult> Index()
        {
            var marks = await _context.Marks.Include(m => m.Student).ToListAsync();
            return View(marks);
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var marks = await _context.Marks
                .Include(m => m.Student)
                .FirstOrDefaultAsync(m => m.MarkId == id);

            if (marks == null) return NotFound();

            return View(marks);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Name");
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Marks model)
        {
            if (ModelState.IsValid)
            {
                _context.Marks.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Name", model.StudentId);
            return View(model);
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var marks = await _context.Marks.FindAsync(id);
            if (marks == null) return NotFound();

            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Name", marks.StudentId);
            return View(marks);
        }

        // EDIT POST (SAFE UPDATE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Marks model)
        {
            if (id != model.MarkId) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Name", model.StudentId);
                return View(model);
            }

            var marks = await _context.Marks.FindAsync(id);
            if (marks == null) return NotFound();

            marks.Subject = model.Subject;
            marks.MidSem = model.MidSem;
            marks.FinalExam = model.FinalExam;
            marks.Assignment = model.Assignment;
            marks.Practical = model.Practical;
            marks.StudentId = model.StudentId;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var marks = await _context.Marks
                .Include(m => m.Student)
                .FirstOrDefaultAsync(m => m.MarkId == id);

            if (marks == null) return NotFound();

            return View(marks);
        }

        // DELETE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var marks = await _context.Marks.FindAsync(id);

            if (marks != null)
            {
                _context.Marks.Remove(marks);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}