using FluentValidation;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;

public class DisciplinaFbObterPorNomeValidator : AbstractValidator<DisciplinaFbObterPorNomeRequest>
{
    public DisciplinaFbObterPorNomeValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome da disciplina é obrigatório.")
            .MaximumLength(100).WithMessage("O nome da disciplina não pode exceder 100 caracteres.");
    }
}
