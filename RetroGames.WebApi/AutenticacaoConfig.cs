
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Configuration
{
    public static class AutenticacaoConfig
    {
        public static IServiceCollection AddAutenticacao(
            this IServiceCollection services)
        {
            services
                .AddAuthentication(
                    CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(opcoes =>
                {
                    // Define o nome do cookie de sessão.
                    opcoes.Cookie.Name = "retrogames.sessao";

                    // Impede o acesso ao cookie por JavaScript.
                    opcoes.Cookie.HttpOnly = true;

                    // Restringe o envio do cookie a requisições do mesmo site.
                    opcoes.Cookie.SameSite = SameSiteMode.Strict;

                    // Define a duração da sessão em duas horas.
                    opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);

                    // Renova a validade da sessão enquanto houver atividade.
                    opcoes.SlidingExpiration = true;

                    // Retorna 401 sem redirecionar para uma página de login.
                    opcoes.Events.OnRedirectToLogin = contexto =>
                    {
                        contexto.Response.StatusCode =
                            StatusCodes.Status401Unauthorized;

                        return contexto.Response.WriteAsJsonAsync(new
                        {
                            responseCode = ResponseCodes.NAO_AUTENTICADO,
                            data = (object?)null,
                            errorMessage = "Usuário não autenticado."
                        });
                    };

                    // Retorna 403 sem redirecionar para uma página de acesso negado.
                    opcoes.Events.OnRedirectToAccessDenied = contexto =>
                    {
                        contexto.Response.StatusCode =
                            StatusCodes.Status403Forbidden;

                        return contexto.Response.WriteAsJsonAsync(new
                        {
                            responseCode = ResponseCodes.ACESSO_NEGADO,
                            data = (object?)null,
                            errorMessage = "Usuário não possui permissão para acessar este recurso."
                        });
                    };
                });

            return services;
        }
    }
}
