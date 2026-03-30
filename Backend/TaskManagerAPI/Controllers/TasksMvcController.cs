using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManagerAPI.Services;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    public class TasksMvcController : Controller
    {
        private readonly ITaskService _service;

        public TasksMvcController(ITaskService service)
        {
            _service = service;
        }

        public async System.Threading.Tasks.Task<IActionResult> Index()
        {
            var tasks = await _service.GetAllTasksAsync();
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async System.Threading.Tasks.Task<IActionResult> Create(CreateTaskDto createTaskDto)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateTaskAsync(createTaskDto);
                return RedirectToAction(nameof(Index));
            }
            return View(createTaskDto);
        }

        public async System.Threading.Tasks.Task<IActionResult> Edit(int id)
        {
            var task = await _service.GetTaskByIdAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        [HttpPost]
        public async System.Threading.Tasks.Task<IActionResult> Edit(int id, TaskDto taskDto)
        {
            if (id != taskDto.Id) return BadRequest();
            
            if (ModelState.IsValid)
            {
                await _service.UpdateTaskAsync(id, taskDto);
                return RedirectToAction(nameof(Index));
            }
            return View(taskDto);
        }

        [HttpPost]
        public async System.Threading.Tasks.Task<IActionResult> Delete(int id)
        {
            await _service.DeleteTaskAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async System.Threading.Tasks.Task<IActionResult> ToggleComplete(int id)
        {
            var task = await _service.GetTaskByIdAsync(id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _service.UpdateTaskAsync(id, task);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
