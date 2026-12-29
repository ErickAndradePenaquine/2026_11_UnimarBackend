using NetDevPack.SimpleMediator;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;

namespace Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;

public class DisciplinaFbObterPorNomeRequest(string nome) : IRequest<CommandResponse<List<DisciplinaFbObterPorNomeResponse>>>
{
    public string Nome { get; } = nome;
}
