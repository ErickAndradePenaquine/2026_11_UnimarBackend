using FluentValidation;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Obter;

public class ProfessorObterValidator : AbstractValidator<ProfessorObterRequest>
{
    public ProfessorObterValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().WithMessage("O ID do professor é obrigatório.")
            .NotEmpty().WithMessage("O ID do professor é obrigatório.");
    }
}