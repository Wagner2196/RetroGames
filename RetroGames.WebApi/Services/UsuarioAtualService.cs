
using Microsoft.AspNetCore.Http;
using RetroGames.Services;
using RetroGames.WebApi.Extensions;

namespace RetroGames.WebApi.Services
{
    public class UsuarioAtualService : IUsuarioAtualService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioAtualService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Obtém o ID do usuário autenticado.
        public int ObterIdUsuario()
        {
            var usuario = _httpContextAccessor.HttpContext?.User;

            if (usuario == null || usuario.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException(
                    "Usuário não autenticado.");

            return usuario.ObterIdUsuario();
        }

        // Obtém o perfil do usuário autenticado.
        public string ObterPerfilUsuario()
        {
            var usuario = _httpContextAccessor.HttpContext?.User;

            if (usuario == null || usuario.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException(
                    "Usuário não autenticado.");

            return usuario.ObterPerfilUsuario();
        }
    }
}
