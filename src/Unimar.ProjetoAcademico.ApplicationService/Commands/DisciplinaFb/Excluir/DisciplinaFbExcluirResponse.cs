namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Excluir;

public class DisciplinaFbExcluirResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
