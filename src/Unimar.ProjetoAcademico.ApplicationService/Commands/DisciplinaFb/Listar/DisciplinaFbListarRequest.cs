using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Listar;

public class DisciplinaFbListarRequest : IRequest<CommandResponse<List<DisciplinaFbListarResponse>>>;
