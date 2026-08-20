using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public enum Priority
{
    Low,
    Medium,
    High,
    Critical
}

public enum TaskStatus
{
    Todo,
    InProgress,
    Done
}

public class TodoTask
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public Priority Priority { get; set; }

    public TaskStatus Status { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsArchived { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
