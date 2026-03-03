using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models
{
    public class Tasks
    {
        [Key]
        public int TaskId { get; set; }

        public string? TaskTitle { get; set; }

        public string? TaskDescription { get; set; }

        public DateTime? TaskDueDate { get; set; }

        public string? TaskStatus { get; set; }

        public string? TaskRemarks { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public DateTime? UpdatedOn { get; set; }

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
