using Microsoft.AspNetCore.Mvc;
using Unimar.ProjetoAcademico.Api.Controllers.Base;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Adicionar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Atualizar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Excluir;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Listar;
using Unimar.ProjetoAcademico.ApplicationService.Commands.Professor.Obter;
using Unimar.ProjetoAcademico.ApplicationService.DTOs;
using Unimar.ProjetoAcademico.ApplicationService.Interfaces.Services;

namespace Unimar.ProjetoAcademico.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessorController(IAppServiceProfessor appServiceProfessor) : UnimarControllerBase
    {
        [HttpGet("obter/{id:guid}")]
        [ProducesResponseType(typeof(CommandResponse<ProfessorObterResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Obter(Guid id)
        {
            var commandResponse = await appServiceProfessor.ObterAsync(new ProfessorObterRequest(id));
            return RespostaCustomizada(commandResponse);
        }

        [HttpGet("listar")]
        [ProducesResponseType(typeof(CommandResponse<IEnumerable<ProfessorListarResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Listar()
        {
            var commandResponse = await appServiceProfessor.ListarAsync(new ProfessorListarRequest());
            return RespostaCustomizada(commandResponse);
        }

        [HttpPost("adicionar")]
        [ProducesResponseType(typeof(CommandResponse<ProfessorAdicionarResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Adicionar(ProfessorAdicionarRequest request)
        {
            var commandResponse = await appServiceProfessor.AdicionarAsync(request);
            return RespostaCustomizada(commandResponse);
        }

        [HttpPut("atualizar")]
        [ProducesResponseType(typeof(CommandResponse<ProfessorAtualizarResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Atualizar(ProfessorAtualizarRequest request)
        {
            var commandResponse = await appServiceProfessor.AtualizarAsync(request);
            return RespostaCustomizada(commandResponse);
        }

        [HttpDelete("excluir/{id:guid}")]
        [ProducesResponseType(typeof(CommandResponse<ProfessorExcluirResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var commandResponse = await appServiceProfessor.ExcluirAsync(new ProfessorExcluirRequest(id));
            return RespostaCustomizada(commandResponse);
        }
    }
}
