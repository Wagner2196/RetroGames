
using RetroGames.Model.Model;

namespace RetroGames.Services
{
    public interface IAutenticacaoService
    {
        // Autentica um usuário com e-mail e senha.
        // Retorna o usuário quando as credenciais são válidas.
        Task<Usuario?> AutenticarAsync(
            string email,
            string senha);

        // Garante que exista um administrador inicial.
        Task GarantirAdministradorInicialAsync(
            string email,
            string senha);

        // Redefine a senha de um usuário.
        Task RedefinirSenhaAsync(
            string email,
            string novaSenha);
    }
}
