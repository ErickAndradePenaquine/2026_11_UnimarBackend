using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Obter;

public class DisciplinaFbObterRequest(string id) : IRequest<CommandResponse<DisciplinaFbObterResponse>>
{
    public string Id { get; } = id;
}
