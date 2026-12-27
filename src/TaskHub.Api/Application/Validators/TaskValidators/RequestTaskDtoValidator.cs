using FluentValidation;
using TaskHub.Api.Application.Dtos;

namespace TaskHub.Api.Application.Validators.TaskValidators
{
    public sealed class RequestTaskDtoValidator : AbstractValidator<RequestTaskDto>
    {
        public RequestTaskDtoValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(t => t)
                .Must(t => !string.IsNullOrWhiteSpace(t.Title) || !string.IsNullOrWhiteSpace(t.Description))
                .WithMessage("Название или описание");

            RuleFor(t => t.Title)
                .MaximumLength(200)
                .WithMessage("Название");

            RuleFor(t => t.Description)
            .MaximumLength(2000)
            .WithMessage("Описание");
  

            RuleFor(t => t.Priority)
                .IsInEnum()
                .WithMessage("Приоритет");
        }
    }
}
