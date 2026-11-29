
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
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
        [AllowAnonymous]
        public async Task<IActionResult> Listar(
            [FromQuery] ListarJogoRequestApiModel request)
        {
            var resultado = await _service.ListarAsync(
                nome: request.Busca,
                idPlataforma: request.IdPlataforma,
                idGenero: request.IdGenero,
                incluirInativos: request.IncluirInativos,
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
        [AllowAnonymous]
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
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Inserir(
            [FromBody] InserirJogoRequestApiModel request)
        {
            var jogo = request.ParaModel();

            var idCriado = await _service.InserirAsync(
                jogo,
                request.IdsGeneros
            );

            var jogoCriado = await _service.BuscarPorIdAsync(idCriado);

            var response =
                new RetroGamesResponseApiModelT<ListarPorIdJogoResponseApiModel>
                {
                    ResponseCode = ResponseCodes.SUCCESS,
                    Data = jogoCriado.ParaDetalheResponse()
                };

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = idCriado },
                response
            );
        }

        // Altera os dados de um jogo e seus gêneros associados.
        [HttpPut("{id}")]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Alterar(
            int id,
            [FromBody] AlterarJogoRequestApiModel request)
        {
            var jogo = request.ParaModel(id);

            await _service.AlterarAsync(
                jogo,
                request.IdsGeneros
            );

            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }

        // Desativa um jogo pelo ID, sem excluir seu registro do banco.
        [HttpDelete("{id}")]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Desativar(int id)
        {
            await _service.DesativarAsync(id);

            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }
    }
}
