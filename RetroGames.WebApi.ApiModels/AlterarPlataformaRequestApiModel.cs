namespace RetroGames.WebApi.ApiModels
{
    // Modelo que recebe os dados necessários para alterar uma plataforma.
    public class AlterarPlataformaRequestApiModel
    {
        // Novo nome da plataforma.
        public string Nome { get; set; } = string.Empty;

        // Novo fabricante da plataforma.
        public string Fabricante { get; set; } = string.Empty;

        // Novo ano de lançamento da plataforma.
        public int AnoLancamento { get; set; }
    }
}