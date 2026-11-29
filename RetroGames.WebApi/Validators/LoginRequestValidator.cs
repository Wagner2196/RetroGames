
using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.ApiModels.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestApiModel>
    {
        public LoginRequestValidator()
        {
            // Verifica se o e-mail foi informado.
            RuleFor(usuario => usuario.Email)
                .NotEmpty()
                .WithMessage("O e-mail é obrigatório.")

                // Verifica se o formato do e-mail é válido.
                .EmailAddress()
                .WithMessage("Informe um e-mail válido.");

            // Verifica se a senha foi informada.
            RuleFor(usuario => usuario.Senha)
                .NotEmpty()
                .WithMessage("A senha é obrigatória.");
        }
    }
}
