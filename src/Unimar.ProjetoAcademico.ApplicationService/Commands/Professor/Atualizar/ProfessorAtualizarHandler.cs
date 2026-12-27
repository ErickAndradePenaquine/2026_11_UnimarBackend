using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Atualizar;

public class ProfessorAtualizarHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorAtualizarRequest, CommandResponse<ProfessorAtualizarResponse>>
{
    public async Task<CommandResponse<ProfessorAtualizarResponse>> Handle(ProfessorAtualizarRequest request, CancellationToken cancellationToken)
    {
        var professor = await repositoryProfessor.GetByAsync(
            tracking: true, 
            predicate: p => p.Id == request.Id, 
            cancellationToken: cancellationToken);

        if (professor is null)
        {
            AddNotification("ProfessorAtualizarHandler", "Professor não encontrado.");
            return new CommandResponse<ProfessorAtualizarResponse>(this);
        }

        request.Adapt(professor);

        repositoryProfessor.Update(professor);

        return new CommandResponse<ProfessorAtualizarResponse>(new ProfessorAtualizarResponse("Professor atualizado com sucesso!"), this);
    }
}
