using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;
using TaskStatusModel = TodoApp.Models.TaskStatus;

namespace TodoApp.Controllers;

public class HomeController : Controller
{
    private readonly TodoDbContext _context;

    public HomeController(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Dashboard()
    {
        var tasks = await _context.Tasks
            .Include(t => t.Category)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            TotalTasks = tasks.Count,
            TodoCount = tasks.Count(t => t.Status == TaskStatusModel.Todo),
            InProgressCount = tasks.Count(t => t.Status == TaskStatusModel.InProgress),
            DoneCount = tasks.Count(t => t.Status == TaskStatusModel.Done),
            TasksByCategory = tasks
                .GroupBy(t => t.CategoryId)
                .Select(g => new CategoryStat
                {
                    CategoryId = g.Key,
                    CategoryName = g.First().Category?.Name ?? "Inconnue",
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList(),
            OverdueTasks = tasks
                .Where(t => t.DueDate.HasValue && t.DueDate < DateTime.Today && t.Status != TaskStatusModel.Done)
                .Count(),
            UpcomingTasks = tasks
                .Count(t => t.DueDate.HasValue && t.DueDate >= DateTime.Today && t.DueDate <= DateTime.Today.AddDays(3) && t.Status != TaskStatusModel.Done)
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
