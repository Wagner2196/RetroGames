
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogoController : ControllerBase
    {
        private readonly IJogoService _service;

        public JogoController(IJogoService service)
        {
            _service = service;
        }

        // Lista os jogos com filtros e paginação.
        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] ListarJogoRequestApiModel request)
        {
            var resultado = await _service.ListarAsync(
                nome: request.Busca,
                idPlataforma: request.IdPlataforma,
                idGenero: request.IdGenero,
                pagina: request.Pagina,
                tamanhoPagina: request.TamanhoPagina);

            var paginaResponse =
                new PaginaResponseApiModel<ListarJogoResponseApiModel>
                {
                    Itens = resultado.Itens
                        .Select(jogo => jogo.ParaResponse())
                        .ToList(),

                    Pagina = request.Pagina,
                    TamanhoPagina = request.TamanhoPagina,
                    TotalItens = resultado.Total,

                    TotalPaginas = (int)Math.Ceiling(
                        (double)resultado.Total / request.TamanhoPagina)
                };

            var response =
                new RetroGamesResponseApiModelT<PaginaResponseApiModel<ListarJogoResponseApiModel>>
                {
                    ResponseCode = ResponseCodes.SUCCESS,
                    Data = paginaResponse
                };

            return Ok(response);
        }

        // Busca um jogo pelo ID, incluindo seus detalhes.
        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var jogo = await _service.BuscarPorIdAsync(id);

            var response =
                new RetroGamesResponseApiModelT<ListarPorIdJogoResponseApiModel>
                {
                    ResponseCode = ResponseCodes.SUCCESS,
                    Data = jogo.ParaDetalheResponse()
                };

            return Ok(response);
        }


        // Cadastra um novo jogo e seus gêneros associados.
        [HttpPost]
        public async Task<IActionResult> Inserir(
            [FromBody] InserirJogoRequestApiModel request)
        {
            // Converte os dados recebidos pela API em um objeto Jogo.
            var jogo = request.ParaModel();

            // Cadastra o jogo e seus gêneros, retornando o ID gerado.
            var idCriado = await _service.InserirAsync(
                jogo,
                request.IdsGeneros
            );

            // Busca o jogo cadastrado para retornar seus dados completos.
            var jogoCriado = await _service.BuscarPorIdAsync(idCriado);

            // Monta o envelope padrão de resposta da API.
            var response = new RetroGamesResponseApiModelT<ListarPorIdJogoResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCCESS,
                Data = jogoCriado.ParaDetalheResponse()
            };

            // Retorna HTTP 201 e informa a rota para consultar o jogo criado.
            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = idCriado },
                response
            );
        }

        // Altera os dados de um jogo e seus gêneros associados.
        [HttpPut("{id}")]
        public async Task<IActionResult> Alterar(
            int id,
            [FromBody] AlterarJogoRequestApiModel request)
        {
            // Converte os dados recebidos em um objeto Jogo.
            // O ID é obtido diretamente da rota.
            var jogo = request.ParaModel(id);

            // Atualiza os dados do jogo e seus gêneros.
            await _service.AlterarAsync(
                jogo,
                request.IdsGeneros
            );

            // Monta o envelope padrão de resposta da API.
            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }

        // Desativa um jogo pelo ID, sem excluir seu registro do banco.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Desativar(int id)
        {
            // Solicita ao Service a desativação do jogo.
            await _service.DesativarAsync(id);

            // Monta o envelope padrão de resposta da API.
            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }

    }
}
