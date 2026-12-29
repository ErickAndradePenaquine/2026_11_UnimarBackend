using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;

public class DisciplinaFbObterPorNomeHandler(
    IRepositoryDisciplinaFb repositoryDisciplinaFb) : ServiceNotification, IRequestHandler<DisciplinaFbObterPorNomeRequest, CommandResponse<List<DisciplinaFbObterPorNomeResponse>>>
{
    public async Task<CommandResponse<List<DisciplinaFbObterPorNomeResponse>>> Handle(DisciplinaFbObterPorNomeRequest request, CancellationToken cancellationToken)
    {
        var disciplinasFb = await repositoryDisciplinaFb.ListByNomeAsync(request.Nome);
        return new CommandResponse<List<DisciplinaFbObterPorNomeResponse>>(disciplinasFb.Adapt<List<DisciplinaFbObterPorNomeResponse>>(), this);
    }
}
