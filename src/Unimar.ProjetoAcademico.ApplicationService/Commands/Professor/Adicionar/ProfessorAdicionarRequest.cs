using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Enumerators;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar
{
    public class ProfessorAdicionarRequest : IRequest<CommandResponse<ProfessorAdicionarResponse>>
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public EnumTitulacao Titulacao { get; set; }
        public string AreaAtuacao { get; set; } = string.Empty;
    }
}
