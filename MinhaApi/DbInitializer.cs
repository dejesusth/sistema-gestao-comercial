using MySqlConnector;

namespace MinhaApi
{
    public static class DbInitializer
    {
        public static void Inicializar(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("ConnectionString 'DefaultConnection' não encontrada.");

            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            // 1. Cria a tabela produtos caso ela ainda não exista no computador
            var sqlTabela = @"
                CREATE TABLE IF NOT EXISTS produtos (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    nome VARCHAR(150) NOT NULL,
                    preco DECIMAL(10,2) NOT NULL,
                    estoque INT NOT NULL DEFAULT 0,
                    ativo TINYINT(1) NOT NULL DEFAULT 1,
                    foto VARCHAR(255) NULL,
                    descricao TEXT NULL
                );";

            using (var cmdTabela = new MySqlCommand(sqlTabela, conn))
            {
                cmdTabela.ExecuteNonQuery();
            }

            // 2. Se a tabela estiver vazia, cadastra os 3 produtos padrão com suas respectivas fotos
            using var cmdCount = new MySqlCommand("SELECT COUNT(*) FROM produtos", conn);
            int totalProdutos = Convert.ToInt32(cmdCount.ExecuteScalar());

            if (totalProdutos == 0)
            {
                var sqlSeed = @"
                    INSERT INTO produtos (nome, preco, estoque, ativo, foto, descricao) VALUES
                    ('iPhone Duo', 30999.00, 12, 1, '861e0786-f4fc-4ec1-ad6c-7e488d4063ae.jpg', 'Smartphone dobrável de última geração com tela ampla de alta definição e câmera dupla avançada.'),
                    ('Notebook Gamer Avell Storm 590', 45999.99, 8, 1, 'a870844e-4e77-4b15-8881-7bfdb8ac482b.jpg', 'Notebook gamer de alto desempenho com teclado retroiluminado RGB e placa de vídeo dedicada.'),
                    ('Mouse Gamer Benq Zowie EC3-DW', 1493.29, 25, 1, 'b2123f5d-fe10-4c61-9941-1d4f98b0de59.jpg', 'Mouse óptico de alta precisão com design ergonômico leve ideal para jogos competitivos.');";

                using var cmdSeed = new MySqlCommand(sqlSeed, conn);
                cmdSeed.ExecuteNonQuery();
            }
        }
    }
}