using TaskTracker.DTOs.TaskDTO;

namespace TaskTracker.Service.TaskServices;

public interface ITaskService
{
    public Task<IEnumerable<TaskResponse?>> GetAllTasksAsync();
    public Task<TaskResponse?> GetTaskByIdAsync(Guid id);
    public Task<TaskResponse> CreateTaskAsync(CreateTaskRequest createTaskRequest, Guid id);
}