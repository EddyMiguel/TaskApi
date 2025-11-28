namespace TasksApi.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; } = false;
    public int Priority { get; set; } = 2; // 1=Alta,2=Media,3=Baja
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
