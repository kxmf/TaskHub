namespace Api.Controllers.Tasks.Request;

/// <summary>
/// Запрос на установку названия задачи
/// </summary>
public record SetTaskTitleRequest
{
    /// <summary>
    /// Название задачи
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Идентификатор пользователя, создавшего задачу
    /// </summary>
    public Guid CreatedByUserId { get; init; }
}