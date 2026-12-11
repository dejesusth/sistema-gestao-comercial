public interface IUsuarioRepository
{
    // Retorna null se não encontrar
    Usuario? BuscarPorEmail(string email);

    // Salva ou limpa o código 2FA, validade e tentativas no banco
    void Atualizar2FA(Usuario usuario);
}