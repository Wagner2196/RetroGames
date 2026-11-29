namespace RetroGames.WebApi.ApiModels
{
    // Modelo que recebe os dados necessários para cadastrar uma plataforma.
    public class InserirPlataformaRequestApiModel
    {
        // Nome da plataforma.
        public string Nome { get; set; } = string.Empty;

        // Fabricante da plataforma.
        public string Fabricante { get; set; } = string.Empty;

        // Ano de lançamento da plataforma.
        public int AnoLancamento { get; set; }
    }
}