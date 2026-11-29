
namespace RetroGames.WebApi.ApiModels
{
    public static class ResponseCodes
    {
        // Código 0 indica que a operação foi realizada com sucesso.
        public const int SUCCESS = 0;

        // Código 1 indica que ocorreu um erro inesperado no servidor.
        public const int ERROR = 1;

        // Código 2 indica que o modelo esperado não foi enviado
        // ou chegou nulo na requisição.
        public const int MODEL_NULL = 2;

        // Código 3 indica que os dados enviados chegaram,
        // mas apresentaram erros de validação.
        public const int MODEL_STATE_INVALIDO = 3;

        // Código 4 indica que o usuário não está autenticado.
        public const int NAO_AUTENTICADO = 4;

        // Código 5 indica que o usuário não possui permissão de acesso.
        public const int ACESSO_NEGADO = 5;

        // Código 6 indica que as credenciais informadas são inválidas.
        public const int CREDENCIAIS_INVALIDAS = 6;
    }
}
