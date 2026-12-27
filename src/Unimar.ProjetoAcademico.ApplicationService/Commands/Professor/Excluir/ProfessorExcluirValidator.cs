using FluentValidation;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Excluir;

public class ProfessorExcluirValidator : AbstractValidator<ProfessorExcluirRequest>
{
    public ProfessorExcluirValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().WithMessage("O ID do professor é obrigatório.")
            .NotEmpty().WithMessage("O ID do professor é obrigatório.");
    }
}