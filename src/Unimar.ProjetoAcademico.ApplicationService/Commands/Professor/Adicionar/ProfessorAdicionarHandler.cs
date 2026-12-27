using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Domain.Interfaces.Repositories;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar
{
    public class ProfessorAdicionarHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorAdicionarRequest, CommandResponse<ProfessorAdicionarResponse>>
    {
        public async Task<CommandResponse<ProfessorAdicionarResponse>> Handle(
            ProfessorAdicionarRequest request,
            CancellationToken cancellationToken)
        {
            var professor = request.Adapt<Domain.Entities.Professor>();

            await repositoryProfessor.AddAsync(professor, cancellationToken);

            return new CommandResponse<ProfessorAdicionarResponse>(
                new ProfessorAdicionarResponse(
                    professor.Id,
                    "Professor adicionado com sucesso."),
                this);
        }
    }
}
