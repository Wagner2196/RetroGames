
using System.Security.Claims;

namespace RetroGames.WebApi.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Obtém o ID do usuário autenticado a partir das Claims.
        public static int ObterIdUsuario(this ClaimsPrincipal usuario)
        {
            var id = usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.Parse(id!);
        }

        // Obtém o nome do usuário autenticado.
        public static string ObterNomeUsuario(this ClaimsPrincipal usuario)
        {
            return usuario.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }

        // Obtém o e-mail do usuário autenticado.
        public static string ObterEmailUsuario(this ClaimsPrincipal usuario)
        {
            return usuario.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }

        // Obtém o perfil do usuário autenticado.
        public static string ObterPerfilUsuario(this ClaimsPrincipal usuario)
        {
            return usuario.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }
    }
}
