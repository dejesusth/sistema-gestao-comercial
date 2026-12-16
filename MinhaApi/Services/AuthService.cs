using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MinhaApi.Services;

// Gerencia as duas etapas do login (senha + código por e-mail) e gera o token de acesso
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

    // ETAPA 1: Confere e-mail e senha, cria o código temporário e envia por e-mail
    public async Task<Etapa2FAResponse> LoginAsync(LoginRequest req)
    {
        // Busca o usuário ativo pelo e-mail informado
        var usuario = _repo.BuscarPorEmail(req.Email)
            ?? throw new UnauthorizedAccessException("Credenciais inválidas.");

        // Compara a senha digitada com a senha criptografada salva no banco
        bool senhaOk = BCrypt.Net.BCrypt.Verify(req.Senha, usuario.SenhaHash);
        if (!senhaOk)
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        // Sorteia um código numérico aleatório de 6 dígitos
        var codigo = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

        // Grava o código no banco com prazo de validade de 5 minutos e zera tentativas anteriores
        usuario.Codigo2FA = codigo;
        usuario.ExpiracaoCodigo2FA = DateTime.UtcNow.AddMinutes(5);
        usuario.Tentativas2FA = 0;
        _repo.Atualizar2FA(usuario);

        // Dispara o e-mail com o código para o usuário
        await _emailService.EnviarCodigo2FAAsync(usuario.Email, usuario.Nome, codigo);

        return new Etapa2FAResponse
        {
            Requer2FA = true,
            Email = usuario.Email,
            Message = "Código de verificação enviado para o seu e-mail."
        };
    }

    // ETAPA 2: Confere o código digitado pelo usuário e libera o token de acesso
    public Task<LoginResponse> Verificar2FAAsync(Verificar2FARequest req)
    {
        var usuario = _repo.BuscarPorEmail(req.Email)
            ?? throw new UnauthorizedAccessException("Solicitação inválida. Faça login novamente.");

        if (string.IsNullOrEmpty(usuario.Codigo2FA))
            throw new UnauthorizedAccessException("Nenhum código pendente. Faça login novamente.");

        // Cancela o código se o usuário errar 5 vezes seguidas
        if (usuario.Tentativas2FA >= 5)
        {
            usuario.Codigo2FA = null;
            usuario.ExpiracaoCodigo2FA = null;
            _repo.Atualizar2FA(usuario);
            throw new UnauthorizedAccessException("Muitas tentativas incorretas. Faça login novamente.");
        }

        // Impede o uso do código se já passaram os 5 minutos de validade
        if (usuario.ExpiracaoCodigo2FA < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Código expirado. Faça login novamente.");

        // Confere se o código digitado é igual ao salvo no banco; se errar, soma uma tentativa
        if (usuario.Codigo2FA != req.Codigo.Trim())
        {
            usuario.Tentativas2FA++;
            _repo.Atualizar2FA(usuario);
            throw new UnauthorizedAccessException("Código incorreto.");
        }

        // Apaga o código do banco após o uso para impedir reutilização
        usuario.Codigo2FA = null;
        usuario.ExpiracaoCodigo2FA = null;
        usuario.Tentativas2FA = 0;
        _repo.Atualizar2FA(usuario);

        // Gera o token definitivo e devolve os dados do usuário logado
        var response = new LoginResponse
        {
            Token = GerarToken(usuario),
            Nome  = usuario.Nome,
            Email = usuario.Email
        };

        return Task.FromResult(response);
    }

    // Cria o token digital (JWT) que identifica o usuário nas próximas requisições
    private string GerarToken(Usuario u)
    {
        // Lê a chave secreta usada para assinar o token
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var creds = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        // Guarda o ID, nome e e-mail do usuário dentro do token
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name,  u.Nome),
            new Claim(ClaimTypes.Email, u.Email)
        };

        // Define o tempo de duração do login lido das configurações
        var expira = DateTime.UtcNow.AddMinutes(
            double.Parse(_config["Jwt:ExpiresInMinutes"]!));

        // Monta e devolve o token pronto em formato de texto
        var token = new JwtSecurityToken(
            issuer:   _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims:   claims,
            expires:  expira,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}