using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;
using System.Reflection.Metadata.Ecma335;
using To_Do_List.Data;
using To_Do_List.Models;

namespace To_Do_List.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TasksController(AppDbContext context, UserManager<AppUser> userManager) {
            _context = context;
            _userManager = userManager;
        }
        
        public async Task<IActionResult> Index(int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);

            int pageSize = 6;

            var userTasksQuery = _context.ToDoItems
                                     .Where(t => t.UserId == user.Id)
                                     .OrderBy(t => t.Id);

            int totalTasks = await userTasksQuery.CountAsync();

            var tasks = await userTasksQuery
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalTasks / pageSize);
            ViewBag.CurrentPage = page;

            return View(tasks);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ToDoItem model)
        {
            //if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);

            model.UserId = user.Id;
            model.CreatedAt = DateTime.Now;

            await _context.ToDoItems.AddAsync(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Saved!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _context.ToDoItems.FindAsync(id);
            if (task == null) return View("Error");

            var user = await _userManager.GetUserAsync(User);
            if (task.UserId != user.Id) return Unauthorized();

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ToDoItem model)
        {
            //if(!ModelState.IsValid) return View(model);

            var task = await _context.ToDoItems.FindAsync(id);
            if (task == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (task.UserId != user.Id) return Unauthorized();

            task.Title = model.Title;
            task.Description = model.Description;
            task.IsCompleted = model.IsCompleted;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.ToDoItems.FindAsync(id);
            if (task == null) return View("Error");

            var user = await _userManager.GetUserAsync(User);
            if (task.UserId != user.Id) return Unauthorized();

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.ToDoItems.FindAsync(id);
            if (task == null) return View("Error");

            var user = await _userManager.GetUserAsync(User);
            if (task.UserId != user.Id) return Unauthorized();

            _context.ToDoItems.Remove(task);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
