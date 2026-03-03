namespace TaskManagementSystem.DTOs
{
    
    public class TaskDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; }
        public string? TaskDescription { get; set; }
        public DateTime? TaskDueDate { get; set; }
        public string TaskStatus { get; set; }
        public string? TaskRemarks { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
