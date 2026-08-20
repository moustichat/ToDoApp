namespace TodoApp.Models;

public class DashboardViewModel
{
    public int TotalTasks { get; set; }
    public int TodoCount { get; set; }
    public int InProgressCount { get; set; }
    public int DoneCount { get; set; }
    public int OverdueTasks { get; set; }
    public int UpcomingTasks { get; set; }
    public List<CategoryStat> TasksByCategory { get; set; } = new();
}

public class CategoryStat
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Count { get; set; }
}
