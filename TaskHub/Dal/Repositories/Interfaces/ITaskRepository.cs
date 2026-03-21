using Dal.Entities;

namespace Dal.Repositories.Interfaces;

/// <summary>
/// Репозиторий задачей
/// </summary>
public interface ITaskRepository
{
    /// <summary>
    /// Создать задачу
    /// </summary>
    /// <param name="title">Название задачи</param>
    /// <param name="createdUtc">Дата и время создания задачи в UTC</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Задача</returns>
    Task<Entities.Task> CreateTaskAsync(string title, Guid createdByUserId, DateTimeOffset createdUtc, CancellationToken cancellationToken);

    /// <summary>
    /// Получить все задачи
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список задач</returns>
    Task<IReadOnlyCollection<Entities.Task>> GetAllTasksAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Получить задачу по идентификатору
    /// </summary>
    /// <param name="taskId">Идентификатор задачи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Задача или null, если задача не найдена</returns>
    Task<Entities.Task?> GetTaskByIdAsync(Guid taskId, CancellationToken cancellationToken);

    /// <summary>
    /// Установить название задача и обновить дату создания, создателя задачи
    /// </summary>
    /// <param name="taskId">Идентификатор пользователя</param>
    /// <param name="title">Имя пользователя</param>
    /// <param name="createdByUserId">Идентификатор пользователя, создавшего задачу</param>
    /// <param name="createdUtc">Дата и время создания задачи в UTC</param>
    /// <param name="cancellationToken">Токен отмены</param>
    System.Threading.Tasks.Task SetTaskTitleAsync(Guid taskId, string title, Guid createdByUserId, DateTimeOffset createdUtc, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить задачу по идентификатору
    /// </summary>
    /// <param name="taskId">Идентификатор задачи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>true, если задача удалена, иначе false</returns>
    Task<bool> DeleteTaskByIdAsync(Guid taskId, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить все задачи
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    System.Threading.Tasks.Task DeleteAllTasksAsync(CancellationToken cancellationToken);

}