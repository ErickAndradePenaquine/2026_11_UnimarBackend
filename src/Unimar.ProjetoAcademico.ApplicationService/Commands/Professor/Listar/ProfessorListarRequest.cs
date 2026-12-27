using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Listar;

public class ProfessorListarRequest : IRequest<CommandResponse<List<ProfessorListarResponse>>>;