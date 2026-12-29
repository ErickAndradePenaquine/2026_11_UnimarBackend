using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Adicionar;

public class DisciplinaFbAdicionarHandler(
    IRepositoryDisciplinaFb repositoryDisciplinaFb) : ServiceNotification, IRequestHandler<DisciplinaFbAdicionarRequest, CommandResponse<DisciplinaFbAdicionarResponse>>
{
    public async Task<CommandResponse<DisciplinaFbAdicionarResponse>> Handle(DisciplinaFbAdicionarRequest request, CancellationToken cancellationToken)
    {
        var disciplinaFb = request.Adapt<Domain.Entities.DisciplinaFb>();

        var id = await repositoryDisciplinaFb.AddAsync(disciplinaFb);

        return new CommandResponse<DisciplinaFbAdicionarResponse>(new DisciplinaFbAdicionarResponse(id, "Disciplina adicionada com sucesso."), this);
    }
}
