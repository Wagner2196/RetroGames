
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        // Lista todos os usuários cadastrados.
        public async Task<List<Usuario>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }
    }
}
