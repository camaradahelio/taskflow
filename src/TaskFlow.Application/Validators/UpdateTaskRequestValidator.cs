using FluentValidation;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Validators;

public sealed class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título da tarefa é obrigatório.")
            .MaximumLength(200).WithMessage("O título da tarefa deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("O status informado é inválido. Valores aceitos: Pending, InProgress, Done.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("A prioridade informada é inválida. Valores aceitos: Low, Medium, High.");
    }
}
