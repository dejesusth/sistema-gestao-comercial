// Define as duas etapas do processo de autenticação com verificação em dois fatores (2FA)
public interface IAuthService
{
    // Etapa 1: valida e-mail e senha e envia o código de verificação por e-mail
    Task<Etapa2FAResponse> LoginAsync(LoginRequest request);

    // Etapa 2: confere o código digitado pelo usuário e libera o token de acesso
    Task<LoginResponse> Verificar2FAAsync(Verificar2FARequest request);
}