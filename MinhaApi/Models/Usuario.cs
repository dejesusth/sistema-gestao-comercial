// Representa os dados de um usuário cadastrado no sistema
public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty; // Senha salva de forma criptografada
    public bool Ativo { get; set; } = true; // Indica se o usuário tem permissão para acessar o sistema

    // Campos usados na verificação em duas etapas (2FA) por e-mail
    public string? Codigo2FA { get; set; } // Código temporário enviado para o e-mail
    public DateTime? ExpiracaoCodigo2FA { get; set; } // Data e hora limite de validade do código
    public int Tentativas2FA { get; set; } = 0; // Conta quantas vezes o usuário errou o código
}