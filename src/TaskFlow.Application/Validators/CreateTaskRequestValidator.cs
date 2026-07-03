using FluentValidation;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Validators;

public sealed class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título da tarefa é obrigatório.")
            .MaximumLength(200).WithMessage("O título da tarefa deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("A prioridade informada é inválida. Valores aceitos: Low, Medium, High.");
    }
}
