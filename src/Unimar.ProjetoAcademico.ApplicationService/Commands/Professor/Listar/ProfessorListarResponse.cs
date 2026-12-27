using Unimar.ProjetoAcademico.Domain.Enumerators;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Listar;

public class ProfessorListarResponse
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public EnumTitulacao Titulacao { get; set; }
    public string AreaAtuacao { get; set; } = string.Empty;
    public DateTimeOffset? DataCadastro { get; set; }
}
