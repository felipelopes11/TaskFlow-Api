using FluentValidation;
using TaskFlow.Application.DTOs.Tasks;

namespace TaskFlow.Application.Validators;

public class TaskItemRequestValidator : AbstractValidator<TaskItemRequest>
{
    public TaskItemRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título da tarefa é obrigatório.")
            .MaximumLength(200).WithMessage("O título não pode ter mais de 200 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("A descrição não pode ter mais de 2000 caracteres.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("A prioridade informada é inválida.");
    }
}
