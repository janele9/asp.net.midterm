namespace TaskTrackerApi.Models;

public abstract class BaseTask
{
    public Guid Id { get; }
    public string Title { get; }
    public DateTime CreatedAt { get; }
    public bool IsCompleted { get; private set; }

    protected BaseTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required");
        Id = Guid.NewGuid();
        Title = title;
        CreatedAt = DateTime.UtcNow;
        IsCompleted = false;
    }

    public delegate void TaskCompletedHandler(BaseTask task);
    public event TaskCompletedHandler? OnTaskCompleted;

    public void CompleteTask()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke(this);
        }
    }
}