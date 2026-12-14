using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Application.Autorisations;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Identite.Domain.Tenants;

namespace Identite.Application.Sessions;

/// <summary>Ouvre ou renouvelle une session et émet le jeton d'accès pour l'école choisie.</summary>
internal sealed class OuvertureDeSession(
    ISessionRepository sessions,
    IEcoleRepository ecoles,
    IHacheurSecret hacheur,
    IEmetteurJetons emetteur,
    TimeProvider temps)
{
    public async Task<Result<SessionOuverte>> OuvrirAsync(Utilisateur utilisateur, string appareilId, string? appareilLibelle, CancellationToken cancellationToken)
    {
        if (utilisateur.EstBloque)
        {
            return IdentiteErrors.CompteBloque;
        }

        if (utilisateur.EstDesactive)
        {
            return IdentiteErrors.CompteDesactive;
        }

        var appareil = Appareil.Depuis(appareilId, appareilLibelle ?? string.Empty);
        if (appareil.IsFailure)
        {
            return appareil.Error;
        }

        var jeton = hacheur.GenererJeton();
        var session = Session.Ouvrir(utilisateur.Id, Empreinte(jeton), appareil.Value, temps);
        sessions.Add(session);

        // Une seule école : elle est choisie d'office.
        var ecolesDeLUtilisateur = utilisateur.Attributions
            .Where(a => a.EstEnVigueur && a.Portee.Ecole is not null)
            .Select(a => a.Portee.Ecole!.Value)
            .Distinct()
            .ToList();
        EcoleId? ecole = ecolesDeLUtilisateur.Count == 1 && await EstActiveAsync(ecolesDeLUtilisateur[0], cancellationToken) ? ecolesDeLUtilisateur[0] : null;
        return Emettre(utilisateur, session, ecole, jeton);
    }

    public async Task<Result<SessionOuverte>> EmettreAsync(Utilisateur utilisateur, Session session, string jeton, Guid? ecoleDemandee, CancellationToken cancellationToken)
    {
        if (ecoleDemandee is null)
        {
            return Emettre(utilisateur, session, null, jeton);
        }

        var ecole = new EcoleId(ecoleDemandee.Value);
        if (utilisateur.RolesDansLEcole(ecole).Count == 0)
        {
            return IdentiteErrors.EcoleNonAutorisee;
        }

        if (!await EstActiveAsync(ecole, cancellationToken))
        {
            return TenantsErrors.EcoleSuspendue;
        }

        return Emettre(utilisateur, session, ecole, jeton);
    }

    public RefreshTokenHache Empreinte(string jeton) => RefreshTokenHache.Depuis(hacheur.Empreinte(jeton)).Value;

    private SessionOuverte Emettre(Utilisateur utilisateur, Session session, EcoleId? ecole, string jeton)
    {
        var roles = NomsDeRoles.DuJeton(utilisateur, ecole);
        var acces = emetteur.Emettre(utilisateur, ecole, roles, session.Id);
        return new SessionOuverte(session.Id.Value, acces.Valeur, acces.ExpireLe, jeton, session.ExpireLe, ecole?.Value, roles);
    }

    private async Task<bool> EstActiveAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        (await ecoles.GetAsync(ecole, cancellationToken))?.EstActive ?? false;
}
