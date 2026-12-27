using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Listar;

public class ProfessorListarHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorListarRequest, CommandResponse<List<ProfessorListarResponse>>>
{
    public async Task<CommandResponse<List<ProfessorListarResponse>>> Handle(ProfessorListarRequest request, CancellationToken cancellationToken)
    {
        var professores = await repositoryProfessor.ListAsync(
            cancellationToken: cancellationToken);

        var professoresResponse = professores.Adapt<List<ProfessorListarResponse>>();

        return new CommandResponse<List<ProfessorListarResponse>>(professoresResponse, this);
    }
}
