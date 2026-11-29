
using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services
{
    public class AutenticacaoService : IAutenticacaoService
    {
        // Repositório que permite acessar os dados dos usuários no banco.
        private readonly IRepositorySet _repositorySet;

        // Responsável por gerar e verificar os hashes das senhas.
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        // Construtor: recebe as dependências por injeção de dependência.
        public AutenticacaoService(
            IRepositorySet repositorySet,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _repositorySet = repositorySet;
            _passwordHasher = passwordHasher;
        }

        // ============================================================
        // AUTENTICAÇÃO DE USUÁRIO
        // ============================================================
        // Retorna o usuário quando as credenciais são válidas.
        // Retorna null quando o usuário não existe, está inativo
        // ou a senha informada está incorreta.
        public async Task<Usuario?> AutenticarAsync(
            string email,
            string senha)
        {
            // 1. Busca o usuário pelo e-mail.
            var usuario = await _repositorySet.Usuario
                .BuscarPorEmailAsync(email);

            // 2. Verifica se o usuário existe e está ativo.
            if (usuario == null || !usuario.Ativo)
                return null;

            // 3. Verifica a senha informada contra o hash armazenado.
            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.SenhaHash,
                senha);

            // 4. Se a senha estiver incorreta, retorna null.
            if (resultado == PasswordVerificationResult.Failed)
                return null;

            // 5. Retorna o usuário autenticado.
            return usuario;
        }

        // ============================================================
        // CRIAÇÃO DO ADMINISTRADOR INICIAL
        // ============================================================
        // Cria o administrador somente se ainda não existir um.
        public async Task GarantirAdministradorInicialAsync(
            string email,
            string senha)
        {
            // 1. Verifica se já existe administrador.
            var existeAdministrador = await _repositorySet.Usuario
                .ExisteAdministradorAsync();

            // 2. Evita criar outro administrador.
            if (existeAdministrador)
                return;

            // 3. Prepara os dados do administrador.
            var administrador = new Usuario
            {
                Nome = "Administrador",
                Email = email,
                Ativo = true,
                DataCadastro = DateTime.Now,
                IdPerfil = PerfilIds.Administrador
            };

            // 4. Gera o hash da senha.
            administrador.SenhaHash = _passwordHasher.HashPassword(
                administrador,
                senha);

            // 5. Insere o administrador no banco.
            await _repositorySet.Usuario.InserirAsync(administrador);
        }

        // ============================================================
        // REDEFINIÇÃO DE SENHA
        // ============================================================
        // Localiza um usuário pelo e-mail, gera um novo hash
        // e atualiza a senha armazenada no banco.
        public async Task RedefinirSenhaAsync(
            string email,
            string novaSenha)
        {
            // 1. Impede a utilização de valores vazios.
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "O e-mail é obrigatório.",
                    nameof(email));

            if (string.IsNullOrWhiteSpace(novaSenha))
                throw new ArgumentException(
                    "A nova senha é obrigatória.",
                    nameof(novaSenha));

            // 2. Busca o usuário pelo e-mail.
            var usuario = await _repositorySet.Usuario
                .BuscarPorEmailAsync(email);

            // 3. Interrompe o processo se o usuário não existir.
            if (usuario == null)
                throw new InvalidOperationException(
                    "Usuário não encontrado.");

            // 4. Gera o hash da nova senha.
            var novoHash = _passwordHasher.HashPassword(
                usuario,
                novaSenha);

            // 5. Atualiza o hash no banco de dados.
            await _repositorySet.Usuario.AtualizarSenhaAsync(
                usuario.Id,
                novoHash);
        }
    }
}
