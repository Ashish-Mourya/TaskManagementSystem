using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.DTOs;

namespace TaskManagementSystem.Models
{
    public class TaskManagementDBContext : DbContext
    {
        public TaskManagementDBContext(DbContextOptions<TaskManagementDBContext> options)
            : base(options)
        {
        }

        public DbSet<Tasks> Tasks { get; set; }
    }
}
