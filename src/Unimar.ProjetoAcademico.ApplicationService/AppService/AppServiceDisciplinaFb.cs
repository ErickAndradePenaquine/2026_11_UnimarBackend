using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Obter;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification;

namespace Unimar.ProjetoAcademico.ApplicationService.AppService;

public class AppServiceDisciplinaFb(IMediator mediator) : ServiceNotification, IAppServiceDisciplinaFb
{
    public async Task<CommandResponse<DisciplinaFbObterResponse>> Obter(DisciplinaFbObterRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public async Task<CommandResponse<List<DisciplinaFbListarResponse>>> Listar(DisciplinaFbListarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public async Task<CommandResponse<DisciplinaFbAdicionarResponse>> Adicionar(DisciplinaFbAdicionarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid()
            ? new CommandResponse<DisciplinaFbAdicionarResponse>(this)
            : commandResponse;
    }

    public async Task<CommandResponse<DisciplinaFbAtualizarResponse>> Atualizar(DisciplinaFbAtualizarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid()
            ? new CommandResponse<DisciplinaFbAtualizarResponse>(this)
            : commandResponse;
    }

    public async Task<CommandResponse<DisciplinaFbExcluirResponse>> Excluir(DisciplinaFbExcluirRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid()
            ? new CommandResponse<DisciplinaFbExcluirResponse>(this)
            : commandResponse;
    }

    public async Task<CommandResponse<List<DisciplinaFbObterPorNomeResponse>>> ObterPorNome(DisciplinaFbObterPorNomeRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }
}
