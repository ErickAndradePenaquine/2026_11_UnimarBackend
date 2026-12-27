namespace Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar
{
    public class ProfessorAdicionarResponse(Guid id, string mensagem)
    {
        public Guid Id { get; } = id;
        public string Mensagem { get; } = mensagem;
    }
}
