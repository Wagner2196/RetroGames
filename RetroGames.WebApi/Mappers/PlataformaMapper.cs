
using RetroGames.Model.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers
{
    // Converte objetos entre a entidade Plataforma e os modelos da API.
    public static class PlataformaMapper
    {
        // Converte uma Plataforma em modelo de resposta da API.
        public static ListarPlataformaResponseApiModel ParaResponse(
            this Plataforma plataforma)
        {
            return new ListarPlataformaResponseApiModel
            {
                Id = plataforma.Id,
                Nome = plataforma.Nome,
                Fabricante = plataforma.Fabricante,
                AnoLancamento = plataforma.AnoLancamento
            };
        }

        // Converte os dados recebidos para uma nova entidade Plataforma.
        public static Plataforma ParaModel(
            this InserirPlataformaRequestApiModel request)
        {
            return new Plataforma
            {
                Nome = request.Nome,
                Fabricante = request.Fabricante,
                AnoLancamento = request.AnoLancamento
            };
        }

        // Converte os dados recebidos para uma entidade Plataforma existente.
        // O ID é recebido separadamente, pois vem da rota da API.
        public static Plataforma ParaModel(
            this AlterarPlataformaRequestApiModel request,
            int id)
        {
            return new Plataforma
            {
                Id = id,
                Nome = request.Nome,
                Fabricante = request.Fabricante,
                AnoLancamento = request.AnoLancamento
            };
        }
    }
}
