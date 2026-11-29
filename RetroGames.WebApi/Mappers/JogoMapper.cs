
using RetroGames.WebApi.ApiModels;
using RetroGames.Services;
using RetroGames.Model.Model;

namespace RetroGames.WebApi.Mappers
{
    // Converte os dados de jogos para os modelos de entrada e resposta da API.
    public static class JogoMapper
    {
        // Converte os dados de um jogo para a listagem do catálogo.
        public static ListarJogoResponseApiModel ParaResponse(
            this JogoDetalheServiceModel detalhe)
        {
            return new ListarJogoResponseApiModel
            {
                Id = detalhe.Jogo.Id,
                Nome = detalhe.Jogo.Nome,
                AnoLancamento = detalhe.Jogo.AnoLancamento,
                Preco = detalhe.Jogo.Preco,
                Estoque = detalhe.Jogo.Estoque,
                Ativo = detalhe.Jogo.Ativo,
                NomePlataforma = detalhe.NomePlataforma,
                DescricaoCondicao = detalhe.DescricaoCondicao,
                Generos = detalhe.Generos
                    .Select(genero => genero.Nome)
                    .ToList()
            };
        }

        // Converte os dados de um jogo para a consulta detalhada.
        public static ListarPorIdJogoResponseApiModel ParaDetalheResponse(
            this JogoDetalheServiceModel detalhe)
        {
            return new ListarPorIdJogoResponseApiModel
            {
                Id = detalhe.Jogo.Id,
                Nome = detalhe.Jogo.Nome,
                Descricao = detalhe.Jogo.Descricao,
                AnoLancamento = detalhe.Jogo.AnoLancamento,
                Preco = detalhe.Jogo.Preco,
                Estoque = detalhe.Jogo.Estoque,
                Ativo = detalhe.Jogo.Ativo,
                IdPlataforma = detalhe.Jogo.IdPlataforma,
                NomePlataforma = detalhe.NomePlataforma,
                IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo,
                DescricaoCondicao = detalhe.DescricaoCondicao,
                Generos = detalhe.Generos
                    .Select(genero => new ListarGeneroResponseApiModel
                    {
                        Id = genero.Id,
                        Nome = genero.Nome
                    })
                    .ToList()
            };
        }

        // Converte os dados recebidos no cadastro para o modelo Jogo.
        public static Jogo ParaModel(
            this InserirJogoRequestApiModel request)
        {
            return new Jogo
            {
                Nome = request.Nome,
                Descricao = request.Descricao,
                AnoLancamento = request.AnoLancamento,
                Preco = request.Preco,
                Estoque = request.Estoque,
                IdPlataforma = request.IdPlataforma,
                IdCondicaoJogo = request.IdCondicaoJogo
            };
        }

        // Converte os dados recebidos na alteração para o modelo Jogo.
        public static Jogo ParaModel(
            this AlterarJogoRequestApiModel request,
            int id)
        {
            return new Jogo
            {
                Id = id,
                Nome = request.Nome,
                Descricao = request.Descricao,
                AnoLancamento = request.AnoLancamento,
                Preco = request.Preco,
                Estoque = request.Estoque,
                Ativo = request.Ativo,
                IdPlataforma = request.IdPlataforma,
                IdCondicaoJogo = request.IdCondicaoJogo
            };
        }
    }
}
