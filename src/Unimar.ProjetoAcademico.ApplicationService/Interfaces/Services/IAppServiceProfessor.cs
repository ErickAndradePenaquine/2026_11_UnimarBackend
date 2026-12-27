using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Obter;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.Infra.CrossCutting.ServiceNotification.Interface;

namespace Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;

public interface IAppServiceProfessor : IServiceNotification
{
    Task<CommandResponse<ProfessorObterResponse>> ObterAsync(ProfessorObterRequest request);
    Task<CommandResponse<List<ProfessorListarResponse>>> ListarAsync(ProfessorListarRequest request);
    Task<CommandResponse<ProfessorAdicionarResponse>> AdicionarAsync(ProfessorAdicionarRequest request);
    Task<CommandResponse<ProfessorAtualizarResponse>> AtualizarAsync(ProfessorAtualizarRequest request);
    Task<CommandResponse<ProfessorExcluirResponse>> ExcluirAsync(ProfessorExcluirRequest request);
}
