using Dal.Repositories.Interfaces;
using Logic.Tasks.Models;
using Logic.Tasks.Services.Interfaces;

namespace Logic.Tasks.Services;

/// <inheritdoc/>
internal sealed class TaskService : ITaskService
{
    /// <summary>
    /// Репозиторий управления задачами
    /// </summary>
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    /// <inheritdoc />
    public async Task<TaskModel> CreateTaskAsync(string title, Guid createdByUserId, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.CreateTaskAsync(title, createdByUserId, DateTimeOffset.UtcNow, cancellationToken);

        return new TaskModel(task.Id, task.Title, task.CreatedByUserId, task.CreatedUtc);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<TaskModel>> GetAllTasksAsync(CancellationToken cancellationToken)
    {
        var tasks = await _taskRepository.GetAllTasksAsync(cancellationToken);

        var result = tasks
            .Select(x => new TaskModel(x.Id, x.Title, x.CreatedByUserId, x.CreatedUtc))
            .ToList()
            .AsReadOnly();

        return result;
    }

    /// <inheritdoc />
    public async Task<TaskModel?> GetTaskByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetTaskByIdAsync(taskId, cancellationToken);

        if (task == null)
            return null;

        return new TaskModel(task.Id, task.Title, task.CreatedByUserId, task.CreatedUtc);
    }

    /// <inheritdoc />
    public async Task SetTaskTitleAsync(Guid taskId, string title, Guid createdByUserId, CancellationToken cancellationToken)
    {
        await _taskRepository.SetTaskTitleAsync(taskId, title, createdByUserId, DateTimeOffset.UtcNow, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteTaskByIdAsync(Guid taskId, CancellationToken cancellationToken)
    {
        return await _taskRepository.DeleteTaskByIdAsync(taskId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAllTasksAsync(CancellationToken cancellationToken)
    {
        await _taskRepository.DeleteAllTasksAsync(cancellationToken);
    }
}