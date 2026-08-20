using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;
using TaskStatusModel = TodoApp.Models.TaskStatus;

namespace TodoApp.Controllers;

public class TasksController : Controller
{
    private readonly TodoDbContext _context;

    public TasksController(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? status, int? categoryId, Priority? priority, string? sortBy, string? searchTerm, bool? overdue, bool? upcoming, int page = 1)
    {
        const int pageSize = 10;
        page = Math.Max(page, 1);

        var tasksQuery = BuildFilteredTasksQuery(status, categoryId, priority, searchTerm, overdue, upcoming)
            .Where(task => !task.IsArchived);
        var orderedTasksQuery = ApplySorting(tasksQuery, sortBy);
        var totalTasks = await orderedTasksQuery.CountAsync();

        await PopulateIndexViewData(status, categoryId, priority, sortBy, searchTerm, overdue, upcoming, page, pageSize, totalTasks);

        var tasks = await orderedTasksQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return View(tasks);
    }

    public async Task<IActionResult> Create()
    {
        await PrepareCreateViewData();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoTask todoTask)
    {
        if (!ModelState.IsValid)
        {
            await PrepareCreateViewData(todoTask.CategoryId, todoTask.Priority);
            return View(todoTask);
        }

        todoTask.CreatedAt = DateTime.Now;
        todoTask.Status = TaskStatusModel.Todo;

        _context.Tasks.Add(todoTask);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Tâche créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, TaskStatusModel newStatus)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        task.Status = newStatus;
        await _context.SaveChangesAsync();

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            return Json(new { status = task.Status.ToString() });
        }

        TempData["Success"] = $"Statut mis à jour : {newStatus}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsUrgent(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        task.Priority = Priority.Critical;
        await _context.SaveChangesAsync();

        TempData["Success"] = "La tâche est maintenant critique.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        task.IsArchived = true;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Tâche archivée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Archived()
    {
        var tasks = await _context.Tasks
            .Include(task => task.Category)
            .Where(task => task.IsArchived)
            .OrderByDescending(task => task.CreatedAt)
            .ToListAsync();

        return View(tasks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unarchive(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        task.IsArchived = false;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Tâche restaurée avec succès.";
        return RedirectToAction(nameof(Archived));
    }

    public async Task<IActionResult> Details(int id)
    {
        var task = await _context.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        await PrepareCreateViewData(task.CategoryId, task.Priority);
        return View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoTask todoTask)
    {
        if (id != todoTask.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PrepareCreateViewData(todoTask.CategoryId, todoTask.Priority);
            return View(todoTask);
        }

        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }

        task.Title = todoTask.Title;
        task.Description = todoTask.Description;
        task.Priority = todoTask.Priority;
        task.DueDate = todoTask.DueDate;
        task.CategoryId = todoTask.CategoryId;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Tâche modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Tâche supprimée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PrepareCreateViewData(int? selectedCategoryId = null, Priority? selectedPriority = null)
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        ViewBag.Priorities = Enum.GetValues<Priority>()
            .Select(p => new SelectListItem
            {
                Value = p.ToString(),
                Text = p.ToString(),
                Selected = selectedPriority.HasValue && p == selectedPriority.Value
            })
            .ToList();
    }

    private IQueryable<TodoTask> BuildFilteredTasksQuery(
        string? status,
        int? categoryId,
        Priority? priority,
        string? searchTerm,
        bool? overdue,
        bool? upcoming)
    {
        var tasksQuery = _context.Tasks
            .Include(t => t.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TaskStatusModel>(status, true, out var parsedStatus))
        {
            tasksQuery = tasksQuery.Where(t => t.Status == parsedStatus);
        }

        if (categoryId.HasValue)
        {
            tasksQuery = tasksQuery.Where(t => t.CategoryId == categoryId.Value);
        }

        if (priority.HasValue)
        {
            tasksQuery = tasksQuery.Where(t => t.Priority == priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var normalizedSearch = searchTerm.Trim();
            tasksQuery = tasksQuery.Where(t =>
                t.Title.Contains(normalizedSearch) ||
                (t.Description != null && t.Description.Contains(normalizedSearch)));
        }

        if (overdue == true)
        {
            tasksQuery = tasksQuery.Where(t =>
                t.DueDate.HasValue &&
                t.DueDate < DateTime.Today &&
                t.Status != TaskStatusModel.Done);
        }

        if (upcoming == true)
        {
            tasksQuery = tasksQuery.Where(t =>
                t.DueDate.HasValue &&
                t.DueDate >= DateTime.Today &&
                t.DueDate <= DateTime.Today.AddDays(3) &&
                t.Status != TaskStatusModel.Done);
        }

        return tasksQuery;
    }

    private IQueryable<TodoTask> ApplySorting(IQueryable<TodoTask> tasksQuery, string? sortBy)
    {
        return sortBy?.ToLowerInvariant() switch
        {
            "priority" => tasksQuery.OrderByDescending(t => t.Priority),
            "duedate" => tasksQuery.OrderBy(t => t.DueDate ?? DateTime.MaxValue),
            "status" => tasksQuery.OrderBy(t => t.Status),
            "title" => tasksQuery.OrderBy(t => t.Title),
            "category" => tasksQuery.OrderBy(t => t.CategoryId),
            _ => tasksQuery.OrderBy(t => t.CreatedAt)
        };
    }

    private async Task PopulateIndexViewData(
        string? status,
        int? categoryId,
        Priority? priority,
        string? sortBy,
        string? searchTerm,
        bool? overdue,
        bool? upcoming,
        int page,
        int pageSize,
        int totalTasks)
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.Statuses = Enum.GetValues<TaskStatusModel>()
            .Select(s => new SelectListItem { Value = s.ToString(), Text = s.ToString() })
            .ToList();

        ViewBag.SelectedStatus = status;
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.SelectedPriority = priority;
        ViewBag.Priorities = Enum.GetValues<Priority>();
        ViewBag.SortBy = sortBy ?? "created";
        ViewBag.SearchTerm = searchTerm;
        ViewBag.Overdue = overdue == true;
        ViewBag.Upcoming = upcoming == true;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalPages = (int)Math.Ceiling(totalTasks / (double)pageSize);
    }
}
