using RetroGames.Model.Model;

namespace RetroGames.Repository
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorEmailAsync(string email);
        Task<Usuario?> BuscarPorIdAsync(int id);
        Task<bool> ExisteAdministradorAsync();
        Task<int> InserirAsync(Usuario usuario);
        Task<List<Usuario>> ObterTodosAsync();
        Task AtualizarSenhaAsync(int id, string senhaHash);
    }
}