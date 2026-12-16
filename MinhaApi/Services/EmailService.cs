using System.Net;
using System.Net.Mail;

namespace MinhaApi.Services
{
    public interface IEmailService
    {
        Task EnviarCodigo2FAAsync(string destinatario, string nome, string codigo);
    }

    // Serviço responsável por enviar o código de verificação por e-mail
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        // Monta e dispara o e-mail com o código de 6 dígitos para o usuário
        public async Task EnviarCodigo2FAAsync(string destinatario, string nome, string codigo)
        {
            // Lê as credenciais do servidor de e-mail salvas nas configurações locais
            var host = _config["Email:Host"]!;
            var porta = int.Parse(_config["Email:Porta"]!);
            var remetente = _config["Email:Remetente"]!;
            var senha = _config["Email:Senha"]!;

            // Conecta ao servidor de envio de e-mail com criptografia ativa (SSL)
            using var client = new SmtpClient(host, porta)
            {
                Credentials = new NetworkCredential(remetente, senha),
                EnableSsl = true
            };

            // Monta o layout HTML do e-mail destacando o código e o prazo de 5 minutos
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

            // Realiza o envio do e-mail
            await client.SendMailAsync(mensagem);
        }
    }
}