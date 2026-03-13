using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_repository.GetAll());

    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] CreateBugRequest request)
    {
        var bug = new BugReportTask(request.Title, request.Severity);
        _repository.Add(bug);
        return CreatedAtAction(nameof(GetAll), new { id = bug.Id }, bug);
    }

    [HttpPut("{id}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = _repository.GetById(id);
        if (task == null) return NotFound();

        task.CompleteTask();
        return Ok(task);
    }
}