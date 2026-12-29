namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Atualizar;

public class DisciplinaFbAtualizarResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
