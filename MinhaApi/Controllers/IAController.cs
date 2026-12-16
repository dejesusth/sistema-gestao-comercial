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

        // Recebe o nome do produto enviado pelo formulário e devolve a descrição gerada pela IA
        [HttpPost("gerar-descricao")]
        public async Task<IActionResult> GerarDescricao(
            [FromBody] GerarDescricaoRequest request)
        {
            // Impede chamar a IA se o nome do produto vier vazio
            if (string.IsNullOrWhiteSpace(request.NomeProduto))
            {
                return BadRequest("Informe o nome do produto.");
            }

            // Chama o serviço que conversa com a API do Gemini
            string descricao = await _iaService.GerarDescricao(
                request.NomeProduto
            );

            return Ok(new { descricao });
        }
    }

    // Modelo simples com o nome do produto recebido na requisição
    public class GerarDescricaoRequest
    {
        public string NomeProduto { get; set; } = string.Empty;
    }
}