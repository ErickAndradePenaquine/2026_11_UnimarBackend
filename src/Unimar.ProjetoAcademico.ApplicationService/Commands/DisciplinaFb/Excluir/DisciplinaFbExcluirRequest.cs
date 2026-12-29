using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Excluir;

public class DisciplinaFbExcluirRequest(string id) : IRequest<CommandResponse<DisciplinaFbExcluirResponse>>
{
    public string Id { get; } = id;
}
