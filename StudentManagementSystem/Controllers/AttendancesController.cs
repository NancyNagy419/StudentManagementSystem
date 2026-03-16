using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Filters;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [LogActionFilter]
    public class AttendancesController : Controller
    {
        private readonly AppDbContext _context;

        public AttendancesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var attendances = _context.Attendances
                .Include(a => a.course)
                .Include(a => a.student)
                .ToList();

            return View(attendances);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var attendance = _context.Attendances
                .Include(a => a.course)
                .Include(a => a.student)
                .FirstOrDefault(a => a.Id == id);

            if (attendance == null) return NotFound();

            return View(attendance);
        }

        public IActionResult Create()
        {
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name");
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                _context.Attendances.Add(attendance);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", attendance.CourseId);
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", attendance.StudentId);
            return View(attendance);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var attendance = _context.Attendances.Find(id);
            if (attendance == null) return NotFound();

            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", attendance.CourseId);
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", attendance.StudentId);
            return View(attendance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Attendance attendance)
        {
            if (id != attendance.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(attendance);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Attendances.Any(e => e.Id == attendance.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", attendance.CourseId);
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", attendance.StudentId);
            return View(attendance);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var attendance = _context.Attendances
                .Include(a => a.course)
                .Include(a => a.student)
                .FirstOrDefault(a => a.Id == id);

            if (attendance == null) return NotFound();

            return View(attendance);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var attendance = _context.Attendances.Find(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
