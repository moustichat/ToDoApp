using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(7)]
    public string? Color { get; set; }

    public List<TodoTask> Tasks { get; set; } = new();
}
