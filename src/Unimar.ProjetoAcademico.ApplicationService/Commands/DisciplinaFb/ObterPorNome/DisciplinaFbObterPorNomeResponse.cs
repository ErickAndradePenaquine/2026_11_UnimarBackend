namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;

public class DisciplinaFbObterPorNomeResponse
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int CargaHoraria { get; set; }
    public string Ementa { get; set; } = string.Empty;
    public int Semestre { get; set; }
}
