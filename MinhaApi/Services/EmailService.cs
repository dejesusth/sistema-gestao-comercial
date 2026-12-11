using System.Net;
using System.Net.Mail;

namespace MinhaApi.Services
{
    public interface IEmailService
    {
        Task EnviarCodigo2FAAsync(string destinatario, string nome, string codigo);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task EnviarCodigo2FAAsync(string destinatario, string nome, string codigo)
        {
            var host = _config["Email:Host"]!;
            var porta = int.Parse(_config["Email:Porta"]!);
            var remetente = _config["Email:Remetente"]!;
            var senha = _config["Email:Senha"]!;

            using var client = new SmtpClient(host, porta)
            {
                Credentials = new NetworkCredential(remetente, senha),
                EnableSsl = true
            };

            var mensagem = new MailMessage
            {
                From = new MailAddress(remetente, "StockFlow - Segurança"),
                Subject = $"{codigo} é o seu código de verificação",
                Body = $@"
                    <div style='font-family: Arial, sans-serif; color: #1f2937;'>
                        <h2>Olá, {nome}!</h2>
                        <p>Use o código abaixo para confirmar seu acesso ao sistema:</p>
                        <h1 style='letter-spacing: 6px; color: #d97706; background: #fef3c7; padding: 12px 20px; display: inline-block; border-radius: 8px;'>
                            {codigo}
                        </h1>
                        <p>Este código expira em <strong>5 minutos</strong>.</p>
                        <p style='font-size: 12px; color: #6b7280;'>Se você não tentou fazer login, ignore este e-mail.</p>
                    </div>",
                IsBodyHtml = true
            };

            mensagem.To.Add(destinatario);

            await client.SendMailAsync(mensagem);
        }
    }
}