using MinhaApi.Models;
using MinhaApi.Services;
using MinhaApi.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MinhaApi.DTOs;

namespace MinhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendaController : ControllerBase
    {
        private readonly IVendaService _service;
        private readonly IHubContext<VendaHub> _hubContext;
        private readonly ILogger<VendaController> _logger;

        public VendaController(
            IVendaService service,
            IHubContext<VendaHub> hubContext,
            ILogger<VendaController> logger)
        {
            _service = service;
            _hubContext = hubContext;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var vendas = _service.GetAll();
            return Ok(vendas);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var venda = _service.GetById(id);

            if (venda == null)
                return NotFound();

            return Ok(venda);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // 1. Registra a venda normalmente
                var criado = _service.Add(dto);

                // 2. Notifica os dashboards conectados
                try
                {
                    await _hubContext.Clients.All.SendAsync(
                        "NovaVenda",
                        new
                        {
                            id = criado.Id,
                            mensagem = "Uma nova venda foi registrada!"
                        }
                    );
                }
                catch (Exception ex)
                {
                    // A venda já foi salva.
                    // Uma falha na notificação não deve invalidar a venda.
                    _logger.LogWarning(
                        ex,
                        "Não foi possível enviar a notificação SignalR."
                    );
                }

                // 3. Retorna a venda criada
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = criado.Id },
                    criado
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao registrar venda.");

                return StatusCode(500, new
                {
                    mensagem = "Erro interno no servidor.",
                    detalhe = ex.Message
                });
            }
        }
    }
}