using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Excluir;

public class DisciplinaFbExcluirHandler(
    IRepositoryDisciplinaFb repositoryDisciplinaFb)
    : ServiceNotification, IRequestHandler<DisciplinaFbExcluirRequest, CommandResponse<DisciplinaFbExcluirResponse>>
{
    public async Task<CommandResponse<DisciplinaFbExcluirResponse>> Handle(
        DisciplinaFbExcluirRequest request, CancellationToken cancellationToken)
    {
        var disciplinaFb = await repositoryDisciplinaFb.GetByIdAsync(request.Id);
        if (disciplinaFb is null)
        {
            AddNotification("DisciplinaFbExcluirHandler", "Disciplina não encontrada.");
            return new CommandResponse<DisciplinaFbExcluirResponse>(this);
        }

        await repositoryDisciplinaFb.DeleteAsync(disciplinaFb.Id);

        return new CommandResponse<DisciplinaFbExcluirResponse>(
            new DisciplinaFbExcluirResponse(disciplinaFb.Id, "Disciplina excluída com sucesso!"), this);
    }
}
