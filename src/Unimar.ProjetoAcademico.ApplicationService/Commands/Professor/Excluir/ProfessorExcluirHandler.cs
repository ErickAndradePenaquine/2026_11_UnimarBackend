using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Excluir;

public class ProfessorExcluirHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorExcluirRequest, CommandResponse<ProfessorExcluirResponse>>
{
    public async Task<CommandResponse<ProfessorExcluirResponse>> Handle(ProfessorExcluirRequest request,
        CancellationToken cancellationToken)
    {
        var professor = await repositoryProfessor.GetByAsync(
            tracking: true, 
            predicate: p => p.Id == request.Id, 
            cancellationToken: cancellationToken);

        if (professor is null)
        {
            AddNotification("ProfessorExcluirHandler", "Professor não encontrado.");
            return new CommandResponse<ProfessorExcluirResponse>(this);
        }

        repositoryProfessor.Delete(professor);

        return new CommandResponse<ProfessorExcluirResponse>(new ProfessorExcluirResponse("Professor excluído com sucesso!"), this);
    }
}
