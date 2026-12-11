public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public string? Codigo2FA { get; set; }
    public DateTime? ExpiracaoCodigo2FA { get; set; }
    public int Tentativas2FA { get; set; } = 0;
}