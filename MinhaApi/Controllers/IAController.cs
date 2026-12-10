
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Services;

namespace MinhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IAController : ControllerBase
    {
        private readonly IAService _iaService;

        public IAController(IAService iaService)
        {
            _iaService = iaService;
        }

        [HttpPost("gerar-descricao")]
        public async Task<IActionResult> GerarDescricao(
            [FromBody] GerarDescricaoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NomeProduto))
            {
                return BadRequest("Informe o nome do produto.");
            }

            string descricao = await _iaService.GerarDescricao(
                request.NomeProduto
            );

            return Ok(new { descricao });
        }
    }

    public class GerarDescricaoRequest
    {
        public string NomeProduto { get; set; } = string.Empty;
    }
}
