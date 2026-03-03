using FluentValidation;
using TaskManagementSystem.DTOs;

namespace TaskManagementSystem.Validators
{
    public class TaskDtoValidator : AbstractValidator<TaskDto>
    {
        public TaskDtoValidator()
        {
            RuleFor(x => x.TaskTitle)
                .NotEmpty().WithMessage("Task Title is required.")
                .MaximumLength(100).WithMessage("Task Title cannot exceed 100 characters.");

            RuleFor(x => x.TaskDescription)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(300).WithMessage("Description cannot exceed 300 characters.");

            RuleFor(x => x.TaskStatus)
                .NotEmpty().WithMessage("Task Status is required.");

            RuleFor(x => x.TaskDueDate)
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Due Date cannot be in the past.")
                .When(x => x.TaskDueDate.HasValue);

            RuleFor(x => x.TaskDescription)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(300).WithMessage("Description cannot exceed 300 characters.");

                
        }
    }
}
