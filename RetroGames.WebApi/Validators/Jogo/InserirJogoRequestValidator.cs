
using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Jogo
{
    // Valida os dados recebidos para cadastrar um jogo.
    public class InserirJogoRequestValidator
        : AbstractValidator<InserirJogoRequestApiModel>
    {
        public InserirJogoRequestValidator()
        {
            // O nome é obrigatório e pode ter até 150 caracteres.
            RuleFor(modelo => modelo.Nome)
                .NotEmpty()
                .WithMessage("O nome do jogo é obrigatório.")
                .MaximumLength(150)
                .WithMessage("O nome do jogo deve ter no máximo 150 caracteres.");

            // A descrição é opcional, mas pode ter até 1000 caracteres.
            RuleFor(modelo => modelo.Descricao)
                .MaximumLength(1000)
                .WithMessage("A descrição deve ter no máximo 1000 caracteres.");

            // O ano de lançamento deve estar entre 1970 e 2100.
            RuleFor(modelo => modelo.AnoLancamento)
                .InclusiveBetween(1970, 2100)
                .WithMessage("O ano de lançamento deve estar entre 1970 e 2100.");

            // O preço deve ser maior que zero.
            RuleFor(modelo => modelo.Preco)
                .GreaterThan(0)
                .WithMessage("O preço deve ser maior que zero.");

            // O estoque não pode ser negativo.
            RuleFor(modelo => modelo.Estoque)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O estoque não pode ser negativo.");

            // A plataforma deve ser informada.
            RuleFor(modelo => modelo.IdPlataforma)
                .GreaterThan(0)
                .WithMessage("A plataforma deve ser informada.");

            // A condição do jogo deve ser informada.
            RuleFor(modelo => modelo.IdCondicaoJogo)
                .GreaterThan(0)
                .WithMessage("A condição do jogo deve ser informada.");

            // Pelo menos um gênero deve ser informado.
            RuleFor(modelo => modelo.IdsGeneros)
                .NotEmpty()
                .WithMessage("Informe pelo menos um gênero para o jogo.");
        }
    }
}
