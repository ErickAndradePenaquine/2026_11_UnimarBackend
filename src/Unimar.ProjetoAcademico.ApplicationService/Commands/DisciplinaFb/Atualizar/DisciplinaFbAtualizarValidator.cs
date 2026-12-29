using FluentValidation;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Atualizar;

public class DisciplinaFbAtualizarValidator : AbstractValidator<DisciplinaFbAtualizarRequest>
{
    public DisciplinaFbAtualizarValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O ID da disciplina é obrigatório.");

        RuleFor(x => x.Nome)
            .NotNull().WithMessage("O nome da disciplina é obrigatório.")
            .NotEmpty().WithMessage("O nome da disciplina é obrigatório.")
            .MaximumLength(200).WithMessage("O nome da disciplina deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Codigo)
            .NotNull().WithMessage("O código da disciplina é obrigatório.")
            .NotEmpty().WithMessage("O código da disciplina é obrigatório.")
            .MaximumLength(50).WithMessage("O código da disciplina deve ter no máximo 50 caracteres.");

        RuleFor(x => x.Ementa)
            .NotNull().WithMessage("A ementa é obrigatória.")
            .NotEmpty().WithMessage("A ementa é obrigatória.");
    }
}
