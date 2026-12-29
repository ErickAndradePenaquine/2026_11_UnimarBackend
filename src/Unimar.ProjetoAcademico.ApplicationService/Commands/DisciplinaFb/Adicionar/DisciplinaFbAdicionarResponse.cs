namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Adicionar;

public class DisciplinaFbAdicionarResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
