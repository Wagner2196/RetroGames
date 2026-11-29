
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi.Services;

namespace RetroGames.WebApi.Configuration
{
    public static class InjecaoDependenciaConfig
    {
        // Registra as dependências da camada Repository.
        public static IServiceCollection AddRepositorios(
            this IServiceCollection services)
        {
            // Fábrica responsável por criar as conexões com o banco.
            services.AddScoped<DbConnectionFactory>();

            // Registra os repositórios concretos.
            services.AddScoped<CondicaoJogoRepository>();
            services.AddScoped<PlataformaRepository>();
            services.AddScoped<GeneroRepository>();
            services.AddScoped<JogoRepository>();
            services.AddScoped<JogoGeneroRepository>();
            services.AddScoped<UsuarioRepository>();
            services.AddScoped<PerfilRepository>();

            // Registra as interfaces compartilhando a mesma instância
            // dos respectivos repositórios concretos.
            services.AddScoped<ICondicaoJogoRepository>(
                provider => provider.GetRequiredService<CondicaoJogoRepository>());

            services.AddScoped<IPlataformaRepository>(
                provider => provider.GetRequiredService<PlataformaRepository>());

            services.AddScoped<IGeneroRepository>(
                provider => provider.GetRequiredService<GeneroRepository>());

            services.AddScoped<IJogoRepository>(
                provider => provider.GetRequiredService<JogoRepository>());

            services.AddScoped<IJogoGeneroRepository>(
                provider => provider.GetRequiredService<JogoGeneroRepository>());

            services.AddScoped<IUsuarioRepository>(
                provider => provider.GetRequiredService<UsuarioRepository>());

            // Registra o conjunto que reúne todos os repositórios.
            services.AddScoped<IRepositorySet, RepositorySet>();

            return services;
        }

        // Registra as dependências da camada Services.
        public static IServiceCollection AddServicosDeNegocio(
            this IServiceCollection services)
        {
            // Registra os serviços concretos de negócio.
            services.AddScoped<CondicaoJogoService>();
            services.AddScoped<GeneroService>();
            services.AddScoped<JogoService>();
            services.AddScoped<UsuarioService>();
            services.AddScoped<PerfilService>();
            services.AddScoped<PlataformaService>();
            services.AddScoped<AutenticacaoService>();

            // Registra o serviço que identifica o usuário da requisição atual.
            services.AddHttpContextAccessor();
            services.AddScoped<IUsuarioAtualService, UsuarioAtualService>();

            // Registra as interfaces compartilhando a instância
            // dos respectivos serviços concretos.
            services.AddScoped<IGeneroService>(
                provider => provider.GetRequiredService<GeneroService>());

            services.AddScoped<ICondicaoJogoService>(
                provider => provider.GetRequiredService<CondicaoJogoService>());

            services.AddScoped<IPlataformaService>(
                provider => provider.GetRequiredService<PlataformaService>());

            services.AddScoped<IJogoService>(
                provider => provider.GetRequiredService<JogoService>());

            services.AddScoped<IAutenticacaoService>(
                provider => provider.GetRequiredService<AutenticacaoService>());

            // Registra o componente responsável por gerar e verificar
            // os hashes das senhas dos usuários.
            services.AddScoped<IPasswordHasher<Usuario>,
                PasswordHasher<Usuario>>();

            return services;
        }
    }
}
