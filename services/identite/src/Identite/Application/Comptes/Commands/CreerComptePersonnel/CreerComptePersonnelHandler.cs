using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.Echanges;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.CreerComptePersonnel;

internal sealed class CreerComptePersonnelHandler(
    IUtilisateurRepository utilisateurs,
    IEcoleRepository ecoles,
    IHacheurSecret hacheur,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<CreerComptePersonnelCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreerComptePersonnelCommand request, CancellationToken cancellationToken)
    {
        var role = request.Role.VersDomaine();
        if (!role.EstPersonnel() || role == Role.AdministrateurPlateforme)
        {
            return IdentiteErrors.RoleNonAttribuable;
        }

        var admin = courant.A(Roles.AdminPlateforme);
        if (!admin && role is (Role.Fondateur or Role.Directeur) && !courant.A(Roles.Fondateur))
        {
            return IdentiteErrors.RoleReserveAuFondateur;
        }

        // L'administrateur désigne l'école ; la direction ne crée de comptes que dans la sienne.
        var ecoleId = admin ? request.EcoleId : courant.EcoleId;
        if (ecoleId is null || (!admin && request.EcoleId is { } autre && autre != ecoleId))
        {
            return IdentiteErrors.EcoleNonAutorisee;
        }

        var ecole = new EcoleId(ecoleId.Value);
        if (await ecoles.GetAsync(ecole, cancellationToken) is null)
        {
            return IdentiteErrors.EcoleIntrouvable;
        }

        var email = Email.Depuis(request.Email);
        var nom = NomAffiche.Depuis(request.Nom);
        if (email.IsFailure || nom.IsFailure)
        {
            return email.IsFailure ? email.Error : nom.Error;
        }

        var utilisateur = await utilisateurs.ParEmailAsync(email.Value, cancellationToken);
        if (utilisateur is null)
        {
            var creation = NouveauCompte(nom.Value, email.Value, request);
            if (creation.IsFailure)
            {
                return creation.Error;
            }

            utilisateur = creation.Value;
            utilisateurs.Add(utilisateur);
        }

        var portee = request.ClasseId is { } classe ? Portee.DeLaClasse(ecole, classe) : Portee.DeLEcole(ecole);
        var attribution = utilisateur.AttribuerRole(role, portee, temps);
        if (attribution.IsFailure && attribution.Error != AutorisationsErrors.RoleDejaAttribue)
        {
            return attribution.Error;
        }

        return utilisateur.Id.Value;
    }

    private Result<Utilisateur> NouveauCompte(NomAffiche nom, Email email, CreerComptePersonnelCommand request)
    {
        Telephone? telephone = null;
        if (!string.IsNullOrWhiteSpace(request.Telephone))
        {
            var saisie = Telephone.Depuis(request.Telephone);
            if (saisie.IsFailure)
            {
                return saisie.Error;
            }

            telephone = saisie.Value;
        }

        var motDePasse = MotDePasseHache.Depuis(hacheur.HacherMotDePasse(request.MotDePasseInitial));
        return motDePasse.IsFailure ? motDePasse.Error : Utilisateur.CreerAvecEmail(nom, email, motDePasse.Value, telephone, temps);
    }
}
