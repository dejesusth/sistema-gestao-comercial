using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MinhaApi.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repo;
    private readonly IConfiguration _config;
    private readonly IEmailService _emailService;

    public AuthService(
        IUsuarioRepository repo,
        IConfiguration config,
        IEmailService emailService)
    {
        _repo = repo;
        _config = config;
        _emailService = emailService;
    }

    // ETAPA 1: Valida credenciais, salva código 2FA e envia por e-mail
    public async Task<Etapa2FAResponse> LoginAsync(LoginRequest req)
    {
        // 1. Busca o usuário ativo pelo e-mail
        var usuario = _repo.BuscarPorEmail(req.Email)
            ?? throw new UnauthorizedAccessException("Credenciais inválidas.");

        // 2. Compara a senha digitada com o hash do banco
        bool senhaOk = BCrypt.Net.BCrypt.Verify(req.Senha, usuario.SenhaHash);
        if (!senhaOk)
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        // 3. Gera código seguro de 6 dígitos
        var codigo = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

        // 4. Salva o código e validade de 5 minutos no banco
        usuario.Codigo2FA = codigo;
        usuario.ExpiracaoCodigo2FA = DateTime.UtcNow.AddMinutes(5);
        usuario.Tentativas2FA = 0;
        _repo.Atualizar2FA(usuario);

        // 5. Envia o código para o e-mail do usuário
        await _emailService.EnviarCodigo2FAAsync(usuario.Email, usuario.Nome, codigo);

        return new Etapa2FAResponse
        {
            Requer2FA = true,
            Email = usuario.Email,
            Message = "Código de verificação enviado para o seu e-mail."
        };
    }

    // ETAPA 2: Valida o código de 6 dígitos e libera o Token JWT
    public Task<LoginResponse> Verificar2FAAsync(Verificar2FARequest req)
    {
        var usuario = _repo.BuscarPorEmail(req.Email)
            ?? throw new UnauthorizedAccessException("Solicitação inválida. Faça login novamente.");

        if (string.IsNullOrEmpty(usuario.Codigo2FA))
            throw new UnauthorizedAccessException("Nenhum código pendente. Faça login novamente.");

        // Bloqueia após 5 tentativas incorretas
        if (usuario.Tentativas2FA >= 5)
        {
            usuario.Codigo2FA = null;
            usuario.ExpiracaoCodigo2FA = null;
            _repo.Atualizar2FA(usuario);
            throw new UnauthorizedAccessException("Muitas tentativas incorretas. Faça login novamente.");
        }

        // Verifica expiração (5 minutos)
        if (usuario.ExpiracaoCodigo2FA < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Código expirado. Faça login novamente.");

        // Verifica se o código digitado confere
        if (usuario.Codigo2FA != req.Codigo.Trim())
        {
            usuario.Tentativas2FA++;
            _repo.Atualizar2FA(usuario);
            throw new UnauthorizedAccessException("Código incorreto.");
        }

        // Limpa o código para que não possa ser reutilizado
        usuario.Codigo2FA = null;
        usuario.ExpiracaoCodigo2FA = null;
        usuario.Tentativas2FA = 0;
        _repo.Atualizar2FA(usuario);

        // Gera o token e monta a resposta original
        var response = new LoginResponse
        {
            Token = GerarToken(usuario),
            Nome  = usuario.Nome,
            Email = usuario.Email
        };

        return Task.FromResult(response);
    }

    private string GerarToken(Usuario u)
    {
        // 1. Chave secreta em bytes
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        // 2. Algoritmo da assinatura: HMAC-SHA256
        var creds = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        // 3. Claims: o que vai no Payload
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name,  u.Nome),
            new Claim(ClaimTypes.Email, u.Email)
        };

        // 4. Expiração lida do appsettings
        var expira = DateTime.UtcNow.AddMinutes(
            double.Parse(_config["Jwt:ExpiresInMinutes"]!));

        // 5. Monta o token
        var token = new JwtSecurityToken(
            issuer:   _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims:   claims,
            expires:  expira,
            signingCredentials: creds);

        // 6. Converte para a string "xxx.yyy.zzz"
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}