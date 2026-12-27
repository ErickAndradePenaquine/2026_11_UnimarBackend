using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Obter;

public class ProfessorObterHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorObterRequest, CommandResponse<ProfessorObterResponse>>
{
    public async Task<CommandResponse<ProfessorObterResponse>> Handle(ProfessorObterRequest request, CancellationToken cancellationToken)
    {
        var professor = await repositoryProfessor.GetByAsync(
            request.Id, 
            cancellationToken: cancellationToken);

        if (professor is null)
        {
            AddNotification("ProfessorObterHandler", "Professor não encontrado.");
            return new CommandResponse<ProfessorObterResponse>(this);
        }

        return new CommandResponse<ProfessorObterResponse>(professor.Adapt<ProfessorObterResponse>(), this);
    }
}
