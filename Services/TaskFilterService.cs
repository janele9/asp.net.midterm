using System.Collections.Generic;
using System.Linq;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public static class TaskFilterService
{
    public static (List<BugReportTask> HighSeverityBugs, double TotalEstimatedHours) FilterTasks(IEnumerable<BaseTask> tasks)
    {
        var highBugs = tasks
            .OfType<BugReportTask>()
            .Where(b => !b.IsCompleted && b.SeverityLevel == SeverityLevel.High)
            .OrderByDescending(b => b.CreatedAt)
            .ToList();

        var totalHours = tasks
            .OfType<FeatureRequestTask>()
            .Where(f => !f.IsCompleted)
            .Sum(f => f.EstimatedHours);

        return (highBugs, totalHours);
    }
}