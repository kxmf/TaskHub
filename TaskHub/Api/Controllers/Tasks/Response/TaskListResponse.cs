namespace Api.Controllers.Tasks.Response;

/// <summary>
/// Ответ с данными списка задач
/// </summary>
public record TaskListResponse
{
    /// <summary>
    /// Список задач
    /// </summary>
    public IReadOnlyCollection<TaskResponse> TaskList { get; init; }

    /// <summary>
    /// Создает ответ с данными задачи
    /// </summary>
    /// <param name="taskList">Список задач</param>
    public TaskListResponse(IReadOnlyCollection<TaskResponse> taskList)
    {
        TaskList = taskList;
    }
}