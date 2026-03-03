using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Controllers
{
    public class TasksController : Controller
    {
        private readonly TaskManagementDBContext _context;

        public TasksController(TaskManagementDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(TaskSearchDto model)
        {
            var query = _context.Tasks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchTitle))
            {
                query = query.Where(t => t.TaskTitle.Contains(model.SearchTitle));
            }

            if (!string.IsNullOrWhiteSpace(model.FilterStatus))
            {
                query = query.Where(t => t.TaskStatus == model.FilterStatus);
            }

            if (model.DueDateFrom.HasValue)
            {
                query = query.Where(t => t.TaskDueDate >= model.DueDateFrom.Value);
            }

            if (model.DueDateTo.HasValue)
            {
                query = query.Where(t => t.TaskDueDate <= model.DueDateTo.Value);
            }

            if (!string.IsNullOrWhiteSpace(model.FilterCreatedBy))
            {
                query = query.Where(t => t.CreatedBy != null && t.CreatedBy.Contains(model.FilterCreatedBy));
            }

            model.Tasks = query
                .OrderByDescending(t => t.CreatedOn)
                .Select(t => new TaskDto
                {
                    TaskId = t.TaskId,
                    TaskTitle = t.TaskTitle,
                    TaskDescription = t.TaskDescription,
                    TaskDueDate = t.TaskDueDate,
                    TaskStatus = t.TaskStatus,
                    TaskRemarks = t.TaskRemarks,
                    CreatedOn = t.CreatedOn,
                    UpdatedOn = t.UpdatedOn,
                    CreatedBy = t.CreatedBy,
                    UpdatedBy = t.UpdatedBy
                })
                .ToList();

            return View(model);
        }

        public IActionResult Details(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null)
                return NotFound();

            var dto = new TaskDto
            {
                TaskId = task.TaskId,
                TaskTitle = task.TaskTitle,
                TaskDescription = task.TaskDescription,
                TaskDueDate = task.TaskDueDate,
                TaskStatus = task.TaskStatus,
                TaskRemarks = task.TaskRemarks,
                CreatedOn = task.CreatedOn,
                UpdatedOn = task.UpdatedOn,
                CreatedBy = task.CreatedBy,
                UpdatedBy = task.UpdatedBy
            };
            return View(dto);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TaskDto { TaskStatus = "Pending" });
        }

        // POST: Tasks/Create
        [HttpPost]
        public IActionResult Create(TaskDto taskDto)
        {
            if (!ModelState.IsValid)
            {
                return View(taskDto);
            }

            taskDto.CreatedOn = DateTime.Now;

            // Map TaskDto to Tasks entity
            var task = new Tasks
            {
                TaskTitle = taskDto.TaskTitle,
                TaskDescription = taskDto.TaskDescription,
                TaskDueDate = taskDto.TaskDueDate,
                TaskStatus = taskDto.TaskStatus,
                TaskRemarks = taskDto.TaskRemarks,
                CreatedOn = taskDto.CreatedOn ?? DateTime.Now,
                CreatedBy = taskDto.CreatedBy,
                UpdatedOn = taskDto.UpdatedOn,
                UpdatedBy = taskDto.UpdatedBy
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Task created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null)
                return NotFound();

            var dto = new TaskDto
            {
                TaskId = task.TaskId,
                TaskTitle = task.TaskTitle,
                TaskDescription = task.TaskDescription,
                TaskDueDate = task.TaskDueDate,
                TaskStatus = task.TaskStatus,
                TaskRemarks = task.TaskRemarks,
                CreatedOn = task.CreatedOn,
                UpdatedOn = task.UpdatedOn,
                CreatedBy = task.CreatedBy,
                UpdatedBy = task.UpdatedBy
            };
            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(int id, TaskDto taskDto)
        {
            if (id != taskDto.TaskId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                return View(taskDto);
            }

            var existingTask = _context.Tasks.AsNoTracking().FirstOrDefault(t => t.TaskId == id);
            if (existingTask == null)
                return NotFound();

            var updatedTask = new Tasks
            {
                TaskId = taskDto.TaskId,
                TaskTitle = taskDto.TaskTitle,
                TaskDescription = taskDto.TaskDescription,
                TaskDueDate = taskDto.TaskDueDate,
                TaskStatus = taskDto.TaskStatus,
                TaskRemarks = taskDto.TaskRemarks,
                CreatedOn = existingTask.CreatedOn,
                CreatedBy = existingTask.CreatedBy,
                UpdatedOn = DateTime.Now,
                UpdatedBy = taskDto.UpdatedBy
            };

            _context.Tasks.Update(updatedTask);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Task updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null)
                return NotFound();

            var dto = new TaskDto
            {
                TaskId = task.TaskId,
                TaskTitle = task.TaskTitle,
                TaskDescription = task.TaskDescription,
                TaskDueDate = task.TaskDueDate,
                TaskStatus = task.TaskStatus,
                TaskRemarks = task.TaskRemarks,
                CreatedOn = task.CreatedOn,
                UpdatedOn = task.UpdatedOn,
                CreatedBy = task.CreatedBy,
                UpdatedBy = task.UpdatedBy
            };
            return View(dto);
        }


        [HttpPost]
        public IActionResult DeleteConfirmed(int TaskId)
        {
            var task = _context.Tasks.Find(TaskId);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Task deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
