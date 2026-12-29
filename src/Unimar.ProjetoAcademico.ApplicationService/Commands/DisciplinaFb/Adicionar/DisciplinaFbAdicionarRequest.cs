using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Adicionar;

public class DisciplinaFbAdicionarRequest : IRequest<CommandResponse<DisciplinaFbAdicionarResponse>>
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int CargaHoraria { get; set; }
    public string Ementa { get; set; } = string.Empty;
    public int Semestre { get; set; }
}
