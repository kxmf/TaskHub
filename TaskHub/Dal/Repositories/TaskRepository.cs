using Dal.Context;
using Dal.Entities;
using Dal.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dal.Repositories;

/// <inheritdoc/>
public sealed class TaskRepository : ITaskRepository
{
    private readonly TaskDbContext _dbContext;

    public TaskRepository(TaskDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    public async Task<Entities.Task> CreateTaskAsync(string title, Guid createdByUserId, DateTimeOffset createdUtc, CancellationToken cancellationToken)
    {
        var taskId = Guid.NewGuid();
        var task = new Entities.Task
        {
            Id = taskId,
            Title = title,
            CreatedByUserId = createdByUserId,
            CreatedUtc = createdUtc
        };

        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return task;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<Entities.Task>> GetAllTasksAsync(CancellationToken cancellationToken)
    {
        var tasks = await _dbContext.Tasks
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return tasks.AsReadOnly();
    }

    /// <inheritdoc/>
    public async Task<Entities.Task?> GetTaskByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        return await _dbContext.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == taskId, cancellationToken);
    }

    /// <inheritdoc/>
    public async System.Threading.Tasks.Task SetTaskTitleAsync(Guid taskId, string title, Guid createdByUserId, DateTimeOffset createdUtc, CancellationToken cancellationToken)
    {
        var task = await _dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == taskId, cancellationToken);

        if (task is null)
        {
            task = new Entities.Task
            {
                Id = taskId,
                Title = title,
                CreatedByUserId = createdByUserId,
                CreatedUtc = createdUtc
            };

            _dbContext.Tasks.Add(task);
        }
        else
            task.Title = title;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteTaskByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _dbContext.Tasks.FirstOrDefaultAsync(x => x.Id == taskId, cancellationToken);

        if (task is null)
            return false;

        _dbContext.Tasks.Remove(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    /// <inheritdoc/>
    public async System.Threading.Tasks.Task DeleteAllTasksAsync(CancellationToken cancellationToken)
    {
        var tasks = await _dbContext.Tasks.ToListAsync(cancellationToken);

        if (tasks.Count is 0)
            return;

        _dbContext.Tasks.RemoveRange(tasks);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}