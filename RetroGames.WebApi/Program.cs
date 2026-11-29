
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using RetroGames.Repository;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.ActionFilters;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Middlewares;
using RetroGames.Services;
using System.Text.Json;

// Carrega as variáveis do arquivo .env.
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Obtém a string de conexão.
var connectionString =
    builder.Configuration["ConnectionStrings:Default"];

// Impede que a aplicação inicie sem a configuração do banco.
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A configuração ConnectionStrings:Default não foi encontrada.");
}

// Obtém as credenciais do administrador inicial.
var adminEmail = builder.Configuration["AdminInicial:Email"];
var adminSenha = builder.Configuration["AdminInicial:Senha"];

// Impede a inicialização sem as credenciais do administrador.
if (string.IsNullOrWhiteSpace(adminEmail)
    || string.IsNullOrWhiteSpace(adminSenha))
{
    throw new InvalidOperationException(
        "As configurações AdminInicial:Email e AdminInicial:Senha são obrigatórias.");
}

// Registra a configuração do banco como Singleton.
builder.Services.AddSingleton(new RepositoryConfig
{
    ConnectionString = connectionString
});

// Registra os validators encontrados no assembly da API.
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Configura a proteção antifalsificação (CSRF).
builder.Services.AddAntiforgery(opcoes =>
{
    opcoes.HeaderName = "X-CSRF-TOKEN";

    opcoes.Cookie.Name = "retrogames.antiforgery";
    opcoes.Cookie.HttpOnly = true;
    opcoes.Cookie.SameSite = SameSiteMode.Strict;

    // HTTPS obrigatório em produção.
    // HTTP permitido somente em desenvolvimento.
    opcoes.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
});

// Registra os Controllers e adiciona os filtros globalmente.
var mvcBuilder = builder.Services.AddControllersWithViews(opcoes =>
{
    opcoes.Filters.Add<FluentValidationFilter>();

    // Valida o token CSRF em POST, PUT e DELETE.
    opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Personaliza as respostas automáticas de erro do ASP.NET Core.
mvcBuilder.ConfigureApiBehaviorOptions(opcoes =>
{
    opcoes.InvalidModelStateResponseFactory = contexto =>
    {
        var errosPorCampo = contexto.ModelState
            .Where(item => item.Value?.Errors.Count > 0
                && !string.IsNullOrWhiteSpace(item.Key))
            .ToDictionary(
                item => JsonNamingPolicy.CamelCase.ConvertName(item.Key),
                item => item.Value!.Errors
                    .Select(erro => erro.ErrorMessage)
                    .ToArray()
            );

        object? dados = errosPorCampo.Count > 0
            ? errosPorCampo
            : null;

        return new BadRequestObjectResult(new
        {
            responseCode = ResponseCodes.MODEL_STATE_INVALIDO,
            data = dados,
            errorMessage = "Há um erro com o modelo enviado."
        });
    };
});

// Configura o Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registra os Repositories.
builder.Services.AddRepositorios();

// Registra os Services.
builder.Services.AddServicosDeNegocio();

// Registra a autenticação por cookie.
builder.Services.AddAutenticacao();

// Registra as políticas de autorização.
builder.Services.AddAutorizacao();

// Registra o tratamento global de exceções.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Ativa a resposta padrão para exceções não tratadas.
builder.Services.AddProblemDetails();

var app = builder.Build();

// ============================================================
// INICIALIZAÇÃO E OPERAÇÕES INICIAIS
// ============================================================

await using (var escopo = app.Services.CreateAsyncScope())
{
    var autenticacaoService = escopo.ServiceProvider
        .GetRequiredService<IAutenticacaoService>();

    // Garante que exista um administrador inicial no banco.
    await autenticacaoService.GarantirAdministradorInicialAsync(
        adminEmail,
        adminSenha
    );

    // ========================================================
    // REDEFINIÇÃO TEMPORÁRIA DA SENHA DO CLIENTE
    // ========================================================
    // REMOVER ESTE BLOCO DEPOIS DE EXECUTAR A OPERAÇÃO.

    var clienteEmail = builder.Configuration[
        "ClienteRedefinir:Email"];

    var clienteNovaSenha = builder.Configuration[
        "ClienteRedefinir:NovaSenha"];

    // Executa somente quando as configurações temporárias existem.
    if (!string.IsNullOrWhiteSpace(clienteEmail)
        || !string.IsNullOrWhiteSpace(clienteNovaSenha))
    {
        // Permite a operação somente em desenvolvimento.
        if (!app.Environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "A redefinição temporária só pode ser executada em desenvolvimento.");
        }

        // Exige as duas configurações.
        if (string.IsNullOrWhiteSpace(clienteEmail)
            || string.IsNullOrWhiteSpace(clienteNovaSenha))
        {
            throw new InvalidOperationException(
                "Informe o e-mail e a nova senha do usuário Cliente.");
        }

        // Executa a redefinição usando o serviço de autenticação.
        await autenticacaoService.RedefinirSenhaAsync(
            clienteEmail,
            clienteNovaSenha
        );
    }
}

// Ativa o tratamento global de exceções.
app.UseExceptionHandler();

// Configura o Swagger no ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(opcoes =>
    {
        // Adiciona automaticamente o token CSRF
        // nas requisições POST, PUT e DELETE.
        opcoes.UseRequestInterceptor(@"
            (request) => {
                const metodo = (request.method || 'GET').toUpperCase();

                request.credentials = 'same-origin';

                if (!['POST', 'PUT', 'DELETE'].includes(metodo)) {
                    return request;
                }

                const obterCookie = (nome) => {
                    const cookie = document.cookie
                        .split('; ')
                        .find(item => item.startsWith(nome + '='));

                    return cookie
                        ? cookie.substring(nome.length + 1)
                        : null;
                };

                const obterToken = async () => {
                    let token = obterCookie('XSRF-TOKEN');

                    if (!token) {
                        await fetch('/api/Autenticacao/csrf', {
                            credentials: 'same-origin'
                        });

                        token = obterCookie('XSRF-TOKEN');
                    }

                    return token;
                };

                return obterToken().then(token => {
                    if (token) {
                        request.headers = request.headers || {};

                        request.headers['X-CSRF-TOKEN'] =
                            decodeURIComponent(token);
                    }

                    return request;
                });
            }
        ");
    });
}

app.UseHttpsRedirection();

// Identifica o usuário por meio do cookie de sessão.
app.UseAuthentication();

// Verifica se o usuário possui autorização para acessar o recurso.
app.UseAuthorization();

app.MapControllers();

app.Run();
