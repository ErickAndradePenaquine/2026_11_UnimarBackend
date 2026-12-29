using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Listar;

public class DisciplinaFbListarHandler(
    IRepositoryDisciplinaFb repositoryDisciplinaFb): ServiceNotification, IRequestHandler<DisciplinaFbListarRequest, CommandResponse<List<DisciplinaFbListarResponse>>>
{
    public async Task<CommandResponse<List<DisciplinaFbListarResponse>>> Handle(DisciplinaFbListarRequest request, CancellationToken cancellationToken)
    {
        var disciplinasFb = await repositoryDisciplinaFb.ListAsync();

        return new CommandResponse<List<DisciplinaFbListarResponse>>(
            disciplinasFb.Adapt<List<DisciplinaFbListarResponse>>(), this);
    }
}
