using System;
using System.Collections.Generic;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    void Add(BaseTask task);
    BaseTask? GetById(Guid id);
}

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll() => _tasks.AsReadOnly();

    public void Add(BaseTask task) => _tasks.Add(task);

    public BaseTask? GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);
}