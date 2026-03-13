namespace TaskTrackerApi.Models;

public record CreateBugRequest(string Title, SeverityLevel Severity);