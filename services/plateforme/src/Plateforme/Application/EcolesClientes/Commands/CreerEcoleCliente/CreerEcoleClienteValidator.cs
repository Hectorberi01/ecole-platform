using FluentValidation;

namespace Plateforme.Application.EcolesClientes.Commands.CreerEcoleCliente;

internal sealed class CreerEcoleClienteValidator : AbstractValidator<CreerEcoleClienteCommand>
{
    public CreerEcoleClienteValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Ville).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Pays).NotEmpty().Length(2);
        RuleFor(c => c.NomContact).NotEmpty().MaximumLength(100);
        RuleFor(c => c.FonctionContact).NotEmpty().MaximumLength(100);
        RuleFor(c => c.TelephoneContact).NotEmpty().MaximumLength(30);
    }
}
