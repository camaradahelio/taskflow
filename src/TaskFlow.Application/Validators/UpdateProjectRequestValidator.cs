using FluentValidation;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Validators;

public sealed class UpdateProjectRequestValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do projeto é obrigatório.")
            .MaximumLength(100).WithMessage("O nome do projeto deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("O status informado é inválido. Valores aceitos: Active, Archived.");
    }
}
