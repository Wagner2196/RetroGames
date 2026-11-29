
namespace RetroGames.WebApi.ApiModels
{
    // Dados enviados pelo cliente para cadastrar um jogo.
    public class InserirJogoRequestApiModel
    {
        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        public int AnoLancamento { get; set; }

        public decimal Preco { get; set; }

        public int Estoque { get; set; }

        public int IdPlataforma { get; set; }

        public int IdCondicaoJogo { get; set; }

        // IDs dos gêneros associados ao jogo.
        public List<int> IdsGeneros { get; set; } = new List<int>();
    }
}
