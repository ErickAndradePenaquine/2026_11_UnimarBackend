using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Obter;

public class DisciplinaFbObterHandler(
    IRepositoryDisciplinaFb repositoryDisciplinaFb) : ServiceNotification, IRequestHandler<DisciplinaFbObterRequest, CommandResponse<DisciplinaFbObterResponse>>
{
    public async Task<CommandResponse<DisciplinaFbObterResponse>> Handle(DisciplinaFbObterRequest request, CancellationToken cancellationToken)
    {
        var disciplinaFb = await repositoryDisciplinaFb.GetByIdAsync(request.Id);
        if (disciplinaFb is null)
        {
            AddNotification("DisciplinaFbObterHandler", "Disciplina não encontrada.");
            return new CommandResponse<DisciplinaFbObterResponse>(this);
        }

        return new CommandResponse<DisciplinaFbObterResponse>(disciplinaFb.Adapt<DisciplinaFbObterResponse>(), this);
    }
}
