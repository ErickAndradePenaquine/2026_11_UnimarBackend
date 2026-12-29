using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Obter;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification.Interface;

namespace Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;

public interface IAppServiceDisciplinaFb : IServiceNotification
{
    Task<CommandResponse<DisciplinaFbObterResponse>> Obter(DisciplinaFbObterRequest request);
    Task<CommandResponse<List<DisciplinaFbListarResponse>>> Listar(DisciplinaFbListarRequest request);
    Task<CommandResponse<DisciplinaFbAdicionarResponse>> Adicionar(DisciplinaFbAdicionarRequest request);
    Task<CommandResponse<DisciplinaFbAtualizarResponse>> Atualizar(DisciplinaFbAtualizarRequest request);
    Task<CommandResponse<DisciplinaFbExcluirResponse>> Excluir(DisciplinaFbExcluirRequest request);
    Task<CommandResponse<List<DisciplinaFbObterPorNomeResponse>>> ObterPorNome(DisciplinaFbObterPorNomeRequest request);
}
