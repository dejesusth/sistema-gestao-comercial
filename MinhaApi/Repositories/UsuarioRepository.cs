using MySqlConnector;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _cs;

    public UsuarioRepository(IConfiguration config)
        => _cs = config.GetConnectionString("DefaultConnection")!;

    public Usuario? BuscarPorEmail(string email)
    {
        using var conn = new MySqlConnection(_cs);
        conn.Open();

        using var cmd = new MySqlCommand(
            "SELECT * FROM usuarios WHERE email = @Email AND ativo = 1",
            conn);
        cmd.Parameters.AddWithValue("@Email", email);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new Usuario
        {
            Id                 = r.GetInt32("id"),
            Nome               = r.GetString("nome"),
            Email              = r.GetString("email"),
            SenhaHash          = r.GetString("senha_hash"),
            Ativo              = r.GetBoolean("ativo"),
            Codigo2FA          = r.IsDBNull(r.GetOrdinal("codigo_2fa")) ? null : r.GetString("codigo_2fa"),
            ExpiracaoCodigo2FA = r.IsDBNull(r.GetOrdinal("expiracao_codigo_2fa")) ? null : r.GetDateTime("expiracao_codigo_2fa"),
            Tentativas2FA      = r.GetInt32("tentativas_2fa")
        };
    }

    public void Atualizar2FA(Usuario usuario)
    {
        using var conn = new MySqlConnection(_cs);
        conn.Open();

        using var cmd = new MySqlCommand(
            @"UPDATE usuarios 
              SET codigo_2fa = @Codigo2FA, 
                  expiracao_codigo_2fa = @ExpiracaoCodigo2FA, 
                  tentativas_2fa = @Tentativas2FA 
              WHERE id = @Id",
            conn);

        cmd.Parameters.AddWithValue("@Codigo2FA", (object?)usuario.Codigo2FA ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ExpiracaoCodigo2FA", (object?)usuario.ExpiracaoCodigo2FA ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Tentativas2FA", usuario.Tentativas2FA);
        cmd.Parameters.AddWithValue("@Id", usuario.Id);

        cmd.ExecuteNonQuery();
    }
}