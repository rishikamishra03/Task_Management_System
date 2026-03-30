using System.Threading.Tasks;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async System.Threading.Tasks.Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllTasksAsync();
            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                DueDate = t.DueDate
            });
        }

        public async System.Threading.Tasks.Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            var task = await _repository.GetTaskByIdAsync(id);
            if (task == null) return null;

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate
            };
        }

        public async System.Threading.Tasks.Task<TaskDto> CreateTaskAsync(CreateTaskDto taskDto)
        {
            var task = new TaskItem
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                IsCompleted = false,
                DueDate = taskDto.DueDate,
                CreatedAt = DateTime.UtcNow
            };

            var createdTask = await _repository.AddTaskAsync(task);
            return new TaskDto
            {
                Id = createdTask.Id,
                Title = createdTask.Title,
                Description = createdTask.Description,
                IsCompleted = createdTask.IsCompleted,
                CreatedAt = createdTask.CreatedAt,
                DueDate = createdTask.DueDate
            };
        }

        public async System.Threading.Tasks.Task<bool> UpdateTaskAsync(int id, TaskDto taskDto)
        {
            var task = await _repository.GetTaskByIdAsync(id);
            if (task == null) return false;

            task.Title = taskDto.Title;
            task.Description = taskDto.Description;
            task.IsCompleted = taskDto.IsCompleted;
            task.DueDate = taskDto.DueDate;

            await _repository.UpdateTaskAsync(task);
            return true;
        }

        public async System.Threading.Tasks.Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _repository.GetTaskByIdAsync(id);
            if (task == null) return false;

            await _repository.DeleteTaskAsync(id);
            return true;
        }
    }
}
