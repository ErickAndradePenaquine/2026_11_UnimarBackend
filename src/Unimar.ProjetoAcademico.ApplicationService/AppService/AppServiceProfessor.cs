using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Obter;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.UoW;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.AppService
{
    public class AppServiceProfessor(IMediator mediator, IUnitOfWork unitOfWork) : ServiceNotification, IAppServiceProfessor
    {
        public async Task<CommandResponse<ProfessorObterResponse>> ObterAsync(ProfessorObterRequest request)
        {
            var commandResponse = await mediator.Send(request);
            AddNotifications(commandResponse.Notificacoes);
            return commandResponse;
        }

        public async Task<CommandResponse<List<ProfessorListarResponse>>> ListarAsync(ProfessorListarRequest request)
        {
            var commandResponse = await mediator.Send(request);
            AddNotifications(commandResponse.Notificacoes);
            return commandResponse;
        }

        public async Task<CommandResponse<ProfessorAdicionarResponse>> AdicionarAsync(ProfessorAdicionarRequest request)
        {
            var commandResponse = await mediator.Send(request);
            AddNotifications(commandResponse.Notificacoes);

            if (IsValid())
            {
                await unitOfWork.CommitAsync();
                AddNotifications(unitOfWork.ServiceNotifications);

                if (IsInvalid())
                    return new CommandResponse<ProfessorAdicionarResponse>(this);
            }

            return commandResponse;
        }

        public async Task<CommandResponse<ProfessorAtualizarResponse>> AtualizarAsync(ProfessorAtualizarRequest request)
        {
            var commandResponse = await mediator.Send(request);
            AddNotifications(commandResponse.Notificacoes);

            if (IsValid())
            {
                await unitOfWork.CommitAsync();
                AddNotifications(unitOfWork.ServiceNotifications);

                if (IsInvalid())
                    return new CommandResponse<ProfessorAtualizarResponse>(this);
            }

            return commandResponse;
        }

        public async Task<CommandResponse<ProfessorExcluirResponse>> ExcluirAsync(ProfessorExcluirRequest request)
        {
            var commandResponse = await mediator.Send(request);
            AddNotifications(commandResponse.Notificacoes);

            if (IsValid())
            {
                await unitOfWork.CommitAsync();
                AddNotifications(unitOfWork.ServiceNotifications);

                if (IsInvalid())
                    return new CommandResponse<ProfessorExcluirResponse>(this);
            }

            return commandResponse;
        }
    }
}
