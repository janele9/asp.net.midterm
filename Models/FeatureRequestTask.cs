namespace TaskTrackerApi.Models;

public class FeatureRequestTask : BaseTask
{
    public double EstimatedHours { get; }

    public FeatureRequestTask(string title, double estimatedHours) : base(title)
    {
        if (estimatedHours < 0) throw new ArgumentOutOfRangeException(nameof(estimatedHours));
        EstimatedHours = estimatedHours;
    }
}