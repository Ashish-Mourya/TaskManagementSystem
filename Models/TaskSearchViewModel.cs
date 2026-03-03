using TaskManagementSystem.DTOs;

namespace TaskManagementSystem.Models
{
    
    public class TaskSearchViewModel
    {
        public string? SearchTitle { get; set; }
        public string? FilterStatus { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public string? FilterCreatedBy { get; set; }

        public List<TaskDto> Tasks { get; set; } = new List<TaskDto>();
    }
}
