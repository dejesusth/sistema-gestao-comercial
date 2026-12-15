
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MinhaApi.Services
{
    public class IAService
    {
private readonly IConfiguration _configuration;
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        public IAService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> GerarDescricao(string nomeProduto)
        {
            string apiKey = _configuration["Gemini:ApiKey"]
                ?? throw new Exception("Chave do Gemini não configurada.");

            string modelo = "gemini-3.5-flash-lite";

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelo}:generateContent";


            string prompt = $@"
Você é um redator de uma loja virtual.

Crie uma descrição comercial CURTA para o produto: {nomeProduto}.

REGRAS:
- Escreva no máximo 10 frases.
- Utilize no máximo 100 palavras.
- Apresente os benefícios do produto.
- Use linguagem profissional e objetiva.
- Não converse com o usuário.
- Não faça perguntas ou cumprimentos.
- Não invente características técnicas.
- Não escreva introduções ou títulos.

Retorne SOMENTE a descrição do produto.
";

            var dados = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    maxOutputTokens = 500,
                    temperature = 0.5
                }
            };

            string json = JsonSerializer.Serialize(dados);

            using var requisicao = new HttpRequestMessage(
                HttpMethod.Post, url);

            requisicao.Headers.Add("x-goog-api-key", apiKey);

            requisicao.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            using var resposta = await _httpClient.SendAsync(requisicao);

            string conteudo = await resposta.Content.ReadAsStringAsync();

            if (!resposta.IsSuccessStatusCode)
            {
                throw new Exception($"Erro do Gemini: {conteudo}");
            }

            using JsonDocument documento = JsonDocument.Parse(conteudo);

            string descricao = documento
                .RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";

            return descricao.Trim();
        }
    }
}
