using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Excluir;

public class ProfessorExcluirRequest(Guid id) : IRequest<CommandResponse<ProfessorExcluirResponse>>
{
    public Guid Id { get; } = id;
}