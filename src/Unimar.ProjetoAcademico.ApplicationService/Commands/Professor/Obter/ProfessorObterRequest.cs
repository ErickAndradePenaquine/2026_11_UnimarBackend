using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Obter;

public class ProfessorObterRequest(Guid id) : IRequest<CommandResponse<ProfessorObterResponse>>
{
    public Guid Id { get; } = id;
}