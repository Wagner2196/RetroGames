
using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Plataforma
{
    // Valida os dados recebidos para cadastrar uma plataforma.
    public class InserirPlataformaRequestValidator
        : AbstractValidator<InserirPlataformaRequestApiModel>
    {
        public InserirPlataformaRequestValidator()
        {
            // O nome é obrigatório e pode ter no máximo 80 caracteres.
            RuleFor(modelo => modelo.Nome)
                .NotEmpty()
                .WithMessage("O nome da plataforma é obrigatório.")
                .MaximumLength(80)
                .WithMessage("O nome da plataforma deve ter no máximo 80 caracteres.");

            // O fabricante é obrigatório e pode ter no máximo 80 caracteres.
            RuleFor(modelo => modelo.Fabricante)
                .NotEmpty()
                .WithMessage("O fabricante da plataforma é obrigatório.")
                .MaximumLength(80)
                .WithMessage("O fabricante deve ter no máximo 80 caracteres.");

            // O ano de lançamento deve estar entre 1970 e 2100.
            RuleFor(modelo => modelo.AnoLancamento)
                .InclusiveBetween(1970, 2100)
                .WithMessage("O ano de lançamento deve estar entre 1970 e 2100.");
        }
    }
}
