using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Filters;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    [SessionAuthorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tasks
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tasks = await _context.Tasks
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => t.DueDate)
                .ToListAsync();

            return View(tasks);
        }

        // GET: Tasks/Upsert/5
        // GET: Tasks/Upsert
        [HttpGet]
        public async Task<IActionResult> Upsert(int? id)
        {
            if (id == null || id == 0)
            {
                // Create Mode
                var task = new TodoTask
                {
                    DueDate = DateTime.Today.AddDays(1)
                };
                return View(task);
            }
            else
            {
                // Edit Mode
                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    return NotFound();
                }
                return View(task);
            }
        }

        // POST: Tasks/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(TodoTask task)
        {
            if (ModelState.IsValid)
            {
                if (task.Id == 0)
                {
                    // Add operation
                    _context.Tasks.Add(task);
                    TempData["Success"] = "Task created successfully!";
                }
                else
                {
                    // Update operation
                    _context.Tasks.Update(task);
                    TempData["Success"] = "Task updated successfully!";
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        // POST: Tasks/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            task.IsCompleted = !task.IsCompleted;
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Task marked as {(task.IsCompleted ? "Completed" : "In Progress")}!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Tasks/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Task deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
