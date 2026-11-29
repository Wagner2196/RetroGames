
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
    public class PlataformaController : ControllerBase
    {
        private readonly IPlataformaService _service;

        public PlataformaController(IPlataformaService service)
        {
            _service = service;
        }

        // Busca uma plataforma pelo ID.
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> ListarPorId(int id)
        {
            var plataforma = await _service.BuscarPorIdAsync(id);

            var response = new RetroGamesResponseApiModelT<ListarPlataformaResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCCESS,
                Data = plataforma!.ParaResponse()
            };

            return Ok(response);
        }

        // Lista as plataformas e retorna o envelope padrão da API.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ObterTodos()
        {
            var plataformas = await _service.ListarAsync();

            var response = new RetroGamesResponseApiModelT<List<ListarPlataformaResponseApiModel>>
            {
                ResponseCode = ResponseCodes.SUCCESS,
                Data = plataformas
                    .Select(plataforma => plataforma.ParaResponse())
                    .ToList()
            };

            return Ok(response);
        }

        // Cadastra uma nova plataforma.
        [HttpPost]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Inserir(
            [FromBody] InserirPlataformaRequestApiModel request)
        {
            var plataforma = request.ParaModel();

            var idCriado = await _service.InserirAsync(plataforma);

            var plataformaCriada = await _service.BuscarPorIdAsync(idCriado);

            var response = new RetroGamesResponseApiModelT<ListarPlataformaResponseApiModel>
            {
                ResponseCode = ResponseCodes.SUCCESS,
                Data = plataformaCriada!.ParaResponse()
            };

            return CreatedAtAction(
                nameof(ListarPorId),
                new { id = idCriado },
                response
            );
        }

        // Altera os dados de uma plataforma existente.
        [HttpPut("{id}")]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Alterar(
            int id,
            [FromBody] AlterarPlataformaRequestApiModel request)
        {
            var plataforma = request.ParaModel(id);

            await _service.AlterarAsync(plataforma);

            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }

        // Exclui uma plataforma pelo ID.
        [HttpDelete("{id}")]
        [Authorize(Policy = Politicas.Administrador)]
        public async Task<IActionResult> Excluir(int id)
        {
            await _service.ExcluirAsync(id);

            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }
    }
}
