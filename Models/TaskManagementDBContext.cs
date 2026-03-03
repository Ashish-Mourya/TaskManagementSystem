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

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<TaskDto>(entity =>
        //    {
        //        entity.ToTable("Tasks");
        //        entity.HasKey(e => e.TaskId);

        //        entity.Property(e => e.TaskId).HasColumnName("TaskId");
        //        entity.Property(e => e.TaskTitle).HasMaxLength(255);
        //        entity.Property(e => e.TaskDueDate).HasColumnType("date");
        //        entity.Property(e => e.TaskStatus).HasMaxLength(50);
        //        entity.Property(e => e.CreatedOn).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
        //        entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        //        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        //        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        //    });
        //}
    }
}
