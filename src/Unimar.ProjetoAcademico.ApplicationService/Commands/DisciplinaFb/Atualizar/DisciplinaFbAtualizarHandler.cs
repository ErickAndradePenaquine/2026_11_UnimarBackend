using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Atualizar;

public class DisciplinaFbAtualizarHandler(
    IRepositoryDisciplinaFb repositoryDisciplinaFb) : ServiceNotification, IRequestHandler<DisciplinaFbAtualizarRequest, CommandResponse<DisciplinaFbAtualizarResponse>>
{
    public async Task<CommandResponse<DisciplinaFbAtualizarResponse>> Handle(
        DisciplinaFbAtualizarRequest request, CancellationToken cancellationToken)
    {
        var disciplinaFb = await repositoryDisciplinaFb.GetByIdAsync(request.Id);
        if (disciplinaFb is null)
        {
            AddNotification("DisciplinaFbAtualizarHandler", "Disciplina não encontrada.");
            return new CommandResponse<DisciplinaFbAtualizarResponse>(this);
        }

        request.Adapt(disciplinaFb);

        await repositoryDisciplinaFb.UpdateAsync(disciplinaFb.Id, disciplinaFb);

        return new CommandResponse<DisciplinaFbAtualizarResponse>(
            new DisciplinaFbAtualizarResponse(disciplinaFb.Id, "Disciplina atualizada com sucesso!"), this);
    }
}
