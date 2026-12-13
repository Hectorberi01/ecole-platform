using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.AmorcerAdministrateurPlateforme;

internal sealed class AmorcerAdministrateurPlateformeHandler(IUtilisateurRepository utilisateurs, IHacheurSecret hacheur, TimeProvider temps)
    : ICommandHandler<AmorcerAdministrateurPlateformeCommand, Result>
{
    public async Task<Result> Handle(AmorcerAdministrateurPlateformeCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Depuis(request.Email);
        var nom = NomAffiche.Depuis(request.Nom);
        if (email.IsFailure || nom.IsFailure)
        {
            return Result.Failure(email.IsFailure ? email.Error : nom.Error);
        }

        // Rejouable à chaque migration : un compte existant n'est jamais modifié (ni mot de passe, ni rôles).
        if (await utilisateurs.ParEmailAsync(email.Value, cancellationToken) is not null)
        {
            return Result.Success();
        }

        var motDePasse = MotDePasseHache.Depuis(hacheur.HacherMotDePasse(request.MotDePasse));
        if (motDePasse.IsFailure)
        {
            return Result.Failure(motDePasse.Error);
        }

        var administrateur = Utilisateur.CreerAvecEmail(nom.Value, email.Value, motDePasse.Value, null, temps);
        var role = administrateur.AttribuerRole(Role.AdministrateurPlateforme, Portee.Plateforme, temps);
        if (role.IsFailure)
        {
            return Result.Failure(role.Error);
        }

        utilisateurs.Add(administrateur);
        return Result.Success();
    }
}
