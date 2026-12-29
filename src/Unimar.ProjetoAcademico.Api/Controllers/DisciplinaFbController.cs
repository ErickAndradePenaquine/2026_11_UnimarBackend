using Microsoft.AspNetCore.Mvc;
using Unimar.ProjetoAcademico.Api.Controllers.Base;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.Obter;
using Unimar.ProjetoAcademico.ApplicationService.Commands.DisciplinaFb.ObterPorNome;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;

namespace Unimar.ProjetoAcademico.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DisciplinaFbController(IAppServiceDisciplinaFb appServiceDisciplinaFb) : UnimarControllerBase
{
    [HttpGet("obter")]
    [ProducesResponseType(typeof(CommandResponse<DisciplinaFbObterResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Obter([FromQuery] string id)
    {
        var commandResponse = await appServiceDisciplinaFb.Obter(new DisciplinaFbObterRequest(id));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("obter-por-nome")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<DisciplinaFbObterPorNomeResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorNome([FromQuery] string nome)
    {
        var commandResponse = await appServiceDisciplinaFb.ObterPorNome(new DisciplinaFbObterPorNomeRequest(nome));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("listar")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<DisciplinaFbListarResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var commandResponse = await appServiceDisciplinaFb.Listar(new DisciplinaFbListarRequest());
        return RespostaCustomizada(commandResponse);
    }

    [HttpPost("adicionar")]
    [ProducesResponseType(typeof(CommandResponse<DisciplinaFbAdicionarResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Adicionar(DisciplinaFbAdicionarRequest request)
    {
        var commandResponse = await appServiceDisciplinaFb.Adicionar(request);
        return RespostaCustomizada(commandResponse);
    }

    [HttpPut("atualizar")]
    [ProducesResponseType(typeof(CommandResponse<DisciplinaFbAtualizarResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Atualizar(DisciplinaFbAtualizarRequest request)
    {
        var commandResponse = await appServiceDisciplinaFb.Atualizar(request);
        return RespostaCustomizada(commandResponse);
    }

    [HttpDelete("excluir")]
    [ProducesResponseType(typeof(CommandResponse<DisciplinaFbExcluirResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Excluir([FromQuery] string id)
    {
        var commandResponse = await appServiceDisciplinaFb.Excluir(new DisciplinaFbExcluirRequest(id));
        return RespostaCustomizada(commandResponse);
    }
}
