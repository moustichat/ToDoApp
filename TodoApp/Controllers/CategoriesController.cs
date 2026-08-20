using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class CategoriesController : Controller
{
    private readonly TodoDbContext _context;

    public CategoriesController(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .Include(category => category.Tasks)
            .OrderBy(category => category.Name)
            .ToListAsync();

        return View(categories);
    }

    public IActionResult Create()
    {
        return View(new Category { Color = "#6C757D" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (await _context.Categories.AnyAsync(existing => existing.Name == category.Name))
        {
            ModelState.AddModelError(nameof(Category.Name), "Cette catégorie existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Catégorie créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        return category == null ? NotFound() : View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }

        if (await _context.Categories.AnyAsync(existing => existing.Id != id && existing.Name == category.Name))
        {
            ModelState.AddModelError(nameof(Category.Name), "Cette catégorie existe déjà.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        var existingCategory = await _context.Categories.FindAsync(id);
        if (existingCategory == null)
        {
            return NotFound();
        }

        existingCategory.Name = category.Name;
        existingCategory.Color = category.Color;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Catégorie modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .Include(item => item.Tasks)
            .FirstOrDefaultAsync(item => item.Id == id);

        return category == null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories
            .Include(item => item.Tasks)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        if (category.Tasks.Count > 0)
        {
            TempData["Error"] = "Cette catégorie ne peut pas être supprimée car elle contient des tâches.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Catégorie supprimée avec succès.";
        return RedirectToAction(nameof(Index));
    }
}
