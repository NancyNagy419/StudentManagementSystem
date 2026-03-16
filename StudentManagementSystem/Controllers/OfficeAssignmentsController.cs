using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Filters;

namespace StudentManagementSystem.Controllers
{
    [LogActionFilter]
    public class OfficeAssignmentsController : Controller
    {
        private readonly AppDbContext _context;

        public OfficeAssignmentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: OfficeAssignments
        public IActionResult Index()
        {
            var appDbContext = _context.OfficeAssignments.Include(o => o.Instructor).ToList();
            return View(appDbContext);
        }

        // GET: OfficeAssignments/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var officeAssignment = _context.OfficeAssignments
                .Include(o => o.Instructor)
                .FirstOrDefault(m => m.InstructorId == id);
            if (officeAssignment == null)
            {
                return NotFound();
            }

            return View(officeAssignment);
        }

        // GET: OfficeAssignments/Create
        public IActionResult Create()
        {
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Name");
            return View();
        }

        // POST: OfficeAssignments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("InstructorId,Location")] OfficeAssignment officeAssignment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(officeAssignment);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Name", officeAssignment.InstructorId);
            return View(officeAssignment);
        }

        // GET: OfficeAssignments/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var officeAssignment = _context.OfficeAssignments.Find(id);
            if (officeAssignment == null)
            {
                return NotFound();
            }
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Name", officeAssignment.InstructorId);
            return View(officeAssignment);
        }

        // POST: OfficeAssignments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("InstructorId,Location")] OfficeAssignment officeAssignment)
        {
            if (id != officeAssignment.InstructorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(officeAssignment);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OfficeAssignmentExists(officeAssignment.InstructorId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "Name", officeAssignment.InstructorId);
            return View(officeAssignment);
        }

        // GET: OfficeAssignments/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var officeAssignment = _context.OfficeAssignments
                .Include(o => o.Instructor)
                .FirstOrDefault(m => m.InstructorId == id);
            if (officeAssignment == null)
            {
                return NotFound();
            }

            return View(officeAssignment);
        }

        // POST: OfficeAssignments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var officeAssignment = _context.OfficeAssignments.Find(id);
            if (officeAssignment != null)
            {
                _context.OfficeAssignments.Remove(officeAssignment);
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private bool OfficeAssignmentExists(int id)
        {
            return _context.OfficeAssignments.Any(e => e.InstructorId == id);
        }
    }
}
