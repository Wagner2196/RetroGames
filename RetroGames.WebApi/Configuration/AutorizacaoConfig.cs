
using Microsoft.AspNetCore.Authorization;

namespace RetroGames.WebApi.Configuration
{
    public static class AutorizacaoConfig
    {
        public static IServiceCollection AddAutorizacao(
            this IServiceCollection services)
        {
            services.AddAuthorization(opcoes =>
            {
                // Exige autenticação em todas as rotas por padrão.
                opcoes.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();

                // Permite acesso somente aos usuários administradores.
                opcoes.AddPolicy(
                    Politicas.Administrador,
                    politica => politica.RequireRole("Administrador")
                );
            });

            return services;
        }
    }
}
