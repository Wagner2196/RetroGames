
using RetroGames.Model.Model;

namespace RetroGames.Repository
{
    public class UsuarioRepository : RepositoryBase, IUsuarioRepository
    {
        public UsuarioRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        // Busca um usuário pelo endereço de e-mail.
        public async Task<Usuario?> BuscarPorEmailAsync(string email)
        {
            await using var connection = await AbrirConexaoAsync();

            const string sql = @"
                SELECT
                    co_seq_usuario,
                    no_usuario,
                    ds_email,
                    ds_senha_hash,
                    st_ativo,
                    dt_cadastro,
                    co_perfil
                FROM tb_usuario
                WHERE ds_email = @email;
            ";

            await using var command = CriarComando(connection, sql);

            AdicionarParametro(command, "@email", email);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Usuario
            {
                Id = reader.GetInt32("co_seq_usuario"),
                Nome = reader.GetString("no_usuario"),
                Email = reader.GetString("ds_email"),
                SenhaHash = reader.GetString("ds_senha_hash"),
                Ativo = reader.GetBoolean("st_ativo"),
                DataCadastro = reader.GetDateTime("dt_cadastro"),
                IdPerfil = reader.GetInt32("co_perfil")
            };
        }

        // Busca um usuário pelo identificador.
        public async Task<Usuario?> BuscarPorIdAsync(int id)
        {
            await using var connection = await AbrirConexaoAsync();

            const string sql = @"
                SELECT
                    co_seq_usuario,
                    no_usuario,
                    ds_email,
                    ds_senha_hash,
                    st_ativo,
                    dt_cadastro,
                    co_perfil
                FROM tb_usuario
                WHERE co_seq_usuario = @id;
            ";

            await using var command = CriarComando(connection, sql);

            AdicionarParametro(command, "@id", id);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Usuario
            {
                Id = reader.GetInt32("co_seq_usuario"),
                Nome = reader.GetString("no_usuario"),
                Email = reader.GetString("ds_email"),
                SenhaHash = reader.GetString("ds_senha_hash"),
                Ativo = reader.GetBoolean("st_ativo"),
                DataCadastro = reader.GetDateTime("dt_cadastro"),
                IdPerfil = reader.GetInt32("co_perfil")
            };
        }

        // Verifica se existe pelo menos um usuário administrador.
        public async Task<bool> ExisteAdministradorAsync()
        {
            await using var connection = await AbrirConexaoAsync();

            const string sql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM tb_usuario
                    WHERE co_perfil = 1
                );
            ";

            await using var command = CriarComando(connection, sql);

            var resultado = await command.ExecuteScalarAsync();

            return Convert.ToBoolean(resultado);
        }

        // Insere um novo usuário e retorna o ID gerado pelo banco.
        public async Task<int> InserirAsync(Usuario usuario)
        {
            await using var connection = await AbrirConexaoAsync();

            const string sql = @"
                INSERT INTO tb_usuario
                (
                    no_usuario,
                    ds_email,
                    ds_senha_hash,
                    st_ativo,
                    dt_cadastro,
                    co_perfil
                )
                VALUES
                (
                    @nome,
                    @email,
                    @senhaHash,
                    @ativo,
                    @dataCadastro,
                    @idPerfil
                );
            ";

            await using var command = CriarComando(connection, sql);

            AdicionarParametro(command, "@nome", usuario.Nome);
            AdicionarParametro(command, "@email", usuario.Email);
            AdicionarParametro(command, "@senhaHash", usuario.SenhaHash);
            AdicionarParametro(command, "@ativo", usuario.Ativo);
            AdicionarParametro(command, "@dataCadastro", usuario.DataCadastro);
            AdicionarParametro(command, "@idPerfil", usuario.IdPerfil);

            await command.ExecuteNonQueryAsync();

            return checked((int)command.LastInsertedId);
        }

        // Lista todos os usuários cadastrados.
        public async Task<List<Usuario>> ObterTodosAsync()
        {
            await using var connection = await AbrirConexaoAsync();

            const string sql = @"
                SELECT
                    co_seq_usuario,
                    no_usuario,
                    ds_email,
                    st_ativo,
                    dt_cadastro,
                    co_perfil
                FROM tb_usuario;
            ";

            await using var command = CriarComando(connection, sql);

            await using var reader = await command.ExecuteReaderAsync();

            var usuarios = new List<Usuario>();

            while (await reader.ReadAsync())
            {
                usuarios.Add(new Usuario
                {
                    Id = reader.GetInt32("co_seq_usuario"),
                    Nome = reader.GetString("no_usuario"),
                    Email = reader.GetString("ds_email"),
                    SenhaHash = string.Empty,
                    Ativo = reader.GetBoolean("st_ativo"),
                    DataCadastro = reader.GetDateTime("dt_cadastro"),
                    IdPerfil = reader.GetInt32("co_perfil")
                });
            }

            return usuarios;
        }

        // Atualiza o hash da senha de um usuário.
        public async Task AtualizarSenhaAsync(int id, string senhaHash)
        {
            await using var connection = await AbrirConexaoAsync();

            const string sql = @"
                UPDATE tb_usuario
                SET ds_senha_hash = @senhaHash
                WHERE co_seq_usuario = @id;
            ";

            await using var command = CriarComando(connection, sql);

            AdicionarParametro(command, "@senhaHash", senhaHash);
            AdicionarParametro(command, "@id", id);

            await command.ExecuteNonQueryAsync();
        }
    }
}
