using System.Threading.Tasks;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories
{
    public interface ITaskRepository
    {
        System.Threading.Tasks.Task<IEnumerable<TaskItem>> GetAllTasksAsync();
        System.Threading.Tasks.Task<TaskItem?> GetTaskByIdAsync(int id);
        System.Threading.Tasks.Task<TaskItem> AddTaskAsync(TaskItem task);
        System.Threading.Tasks.Task UpdateTaskAsync(TaskItem task);
        System.Threading.Tasks.Task DeleteTaskAsync(int id);
    }
}
