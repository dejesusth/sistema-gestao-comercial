public interface IAuthService
{
    Task<Etapa2FAResponse> LoginAsync(LoginRequest request);
    Task<LoginResponse> Verificar2FAAsync(Verificar2FARequest request);
}