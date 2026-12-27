using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar
{
    public class ProfessorAdicionarValidator : AbstractValidator<ProfessorAdicionarRequest>
    {
        public ProfessorAdicionarValidator()
        {
            RuleFor(p => p.Nome)
            .NotEmpty().WithMessage("O nome do professor é obrigatório.")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");

            RuleFor(p => p.Email)
                .NotEmpty().WithMessage("O e-mail é obrigatório.")
                .EmailAddress().WithMessage("O e-mail informado é inválido.")
                .MaximumLength(150).WithMessage("O e-mail deve ter no máximo 150 caracteres.");

            RuleFor(p => p.Titulacao)
                .IsInEnum().WithMessage("A titulação informada é inválida.")
                .NotEmpty().WithMessage("A titulação é obrigatória.");

            RuleFor(p => p.AreaAtuacao)
                .NotEmpty().WithMessage("A área de atuação é obrigatória.")
                .MaximumLength(100).WithMessage("A área deve ter no máximo 100 caracteres.");
        }
    }
}
