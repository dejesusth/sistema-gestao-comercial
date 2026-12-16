using Microsoft.AspNetCore.Mvc;

// Controla as rotas de entrada (login) e validação do código 2FA
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
        => _authService = authService;

    // Etapa 1: recebe e-mail e senha, valida os dados e dispara o código por e-mail
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // Etapa 2: recebe o código de 6 dígitos digitado pelo usuário e libera o acesso
    [HttpPost("verificar-2fa")]
    public async Task<IActionResult> Verificar2FA([FromBody] Verificar2FARequest request)
    {
        try
        {
            var response = await _authService.Verificar2FAAsync(request);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}