
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Constantes;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Extensions;
using System.Security.Claims;

namespace RetroGames.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoService _autenticacaoService;
        private readonly IAntiforgery _antiforgery;

        public AutenticacaoController(
            IAutenticacaoService autenticacaoService,
            IAntiforgery antiforgery)
        {
            _autenticacaoService = autenticacaoService;
            _antiforgery = antiforgery;
        }

        // Emite o token CSRF para o front-end.
        [AllowAnonymous]
        [HttpGet("csrf")]
        public IActionResult Csrf()
        {
            RenovarTokenCsrf();

            return Ok(new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            });
        }

        // Realiza o login do usuário e cria o cookie de sessão.
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestApiModel request)
        {
            var usuario = await _autenticacaoService.AutenticarAsync(
                request.Email,
                request.Senha
            );

            if (usuario == null)
            {
                return Unauthorized(new RetroGamesResponseApiModel
                {
                    ResponseCode = ResponseCodes.CREDENCIAIS_INVALIDAS,
                    ErrorMessage = "E-mail ou senha inválidos."
                });
            }

            var perfil = usuario.IdPerfil == PerfilIds.Administrador
                ? "Administrador"
                : "Cliente";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, perfil)
            };

            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // Gera um novo token vinculado à sessão autenticada.
            RenovarTokenCsrf();

            var usuarioLogado = new UsuarioLogadoResponseApiModel
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = perfil
            };

            var response =
                new RetroGamesResponseApiModelT<UsuarioLogadoResponseApiModel>
                {
                    ResponseCode = ResponseCodes.SUCCESS,
                    Data = usuarioLogado
                };

            return Ok(response);
        }

        // Encerra a sessão do usuário autenticado.
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // Gera um novo token para o estado sem autenticação.
            RenovarTokenCsrf();

            var response = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.SUCCESS
            };

            return Ok(response);
        }

        // Retorna os dados do usuário autenticado.
        [Authorize]
        [HttpGet("eu")]
        public IActionResult Eu()
        {
            var usuarioLogado = new UsuarioLogadoResponseApiModel
            {
                Id = User.ObterIdUsuario(),
                Nome = User.ObterNomeUsuario(),
                Email = User.ObterEmailUsuario(),
                Perfil = User.ObterPerfilUsuario()
            };

            var response =
                new RetroGamesResponseApiModelT<UsuarioLogadoResponseApiModel>
                {
                    ResponseCode = ResponseCodes.SUCCESS,
                    Data = usuarioLogado
                };

            return Ok(response);
        }

        // Atualiza o token CSRF e disponibiliza o valor para o Axios.
        private void RenovarTokenCsrf()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

            Response.Cookies.Append(
                "XSRF-TOKEN",
                tokens.RequestToken!,
                new CookieOptions
                {
                    HttpOnly = false,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Strict,
                    IsEssential = true
                }
            );
        }
    }
}
