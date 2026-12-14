using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using Identite.Contracts.V1;
using Microsoft.EntityFrameworkCore;
using Scolarite.Contracts.V1;

namespace Communication.Infrastructure.Persistence.Annuaire;

/// <summary>Alimente l'annuaire des contacts ; l'inbox enregistre (rejouable : chaque traitement est idempotent).</summary>
internal sealed class AnnuaireProjection(CommunicationDbContext db) :
    IIntegrationEventHandler<UtilisateurCree>,
    IIntegrationEventHandler<CompteTuteurLie>,
    IIntegrationEventHandler<EleveCree>,
    IIntegrationEventHandler<EtatCivilCorrige>,
    IIntegrationEventHandler<TuteurRattache>,
    IIntegrationEventHandler<TuteurDetache>,
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<EleveChangeDeClasse>,
    IIntegrationEventHandler<InscriptionAnnulee>,
    IIntegrationEventHandler<RoleAttribue>,
    IIntegrationEventHandler<RoleRetire>
{
    private static readonly HashSet<string> RolesDeDirection = new(StringComparer.Ordinal) { Roles.Fondateur, Roles.Directeur };

    public async Task HandleAsync(UtilisateurCree data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var contact = await db.Set<ContactUtilisateur>().FindAsync([data.UtilisateurId], cancellationToken);
        if (contact is null)
        {
            db.Set<ContactUtilisateur>().Add(new ContactUtilisateur(data.UtilisateurId, data.Telephone, data.Email));
        }
    }

    public async Task HandleAsync(CompteTuteurLie data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach (var tuteur in await db.Set<TuteurConnu>().Where(t => t.Tuteur == data.TuteurId).ToListAsync(cancellationToken))
        {
            tuteur.Utilisateur = data.UtilisateurId;
        }
    }

    public async Task HandleAsync(EleveCree data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var eleve = await EleveAsync(data.EleveId, cancellationToken);
        eleve.Nom = data.Nom;
        eleve.Prenoms = data.Prenoms;
    }

    public async Task HandleAsync(EtatCivilCorrige data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var eleve = await EleveAsync(data.EleveId, cancellationToken);
        eleve.Nom = data.Nom;
        eleve.Prenoms = data.Prenoms;
    }

    public async Task HandleAsync(TuteurRattache data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var lien = await db.Set<TuteurConnu>().FindAsync([data.EleveId, data.TuteurId], cancellationToken);
        if (lien is null)
        {
            // Compte parent déjà lié pour un autre enfant : repris.
            var utilisateur = await db.Set<TuteurConnu>().Where(t => t.Tuteur == data.TuteurId).Select(t => t.Utilisateur).FirstOrDefaultAsync(cancellationToken);
            db.Set<TuteurConnu>().Add(new TuteurConnu(data.EleveId, data.TuteurId, data.NomTuteur, data.Telephone) { Utilisateur = utilisateur });
            return;
        }

        lien.Nom = data.NomTuteur;
        lien.Telephone = data.Telephone;
    }

    public async Task HandleAsync(TuteurDetache data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<TuteurConnu>().FindAsync([data.EleveId, data.TuteurId], cancellationToken) is { } lien)
        {
            db.Set<TuteurConnu>().Remove(lien);
        }
    }

    public async Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await EleveAsync(data.EleveId, cancellationToken)).Classe = data.ClasseId;
    }

    public async Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await EleveAsync(data.EleveId, cancellationToken)).Classe = data.ClasseId;
    }

    public async Task HandleAsync(EleveChangeDeClasse data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await EleveAsync(data.EleveId, cancellationToken)).Classe = data.NouvelleClasseId;
    }

    public async Task HandleAsync(InscriptionAnnulee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await EleveAsync(data.EleveId, cancellationToken)).Classe = null;
    }

    /// <summary>Seuls les rôles de direction d'une école sont gardés (destinataires des alertes de la plateforme).</summary>
    public async Task HandleAsync(RoleAttribue data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.EcoleId is null || !RolesDeDirection.Contains(data.Role)
            || await db.Set<MembreDirection>().FindAsync([data.AttributionId], cancellationToken) is not null)
        {
            return;
        }

        db.Set<MembreDirection>().Add(new MembreDirection(data.AttributionId, data.UtilisateurId, data.Role));
    }

    public async Task HandleAsync(RoleRetire data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<MembreDirection>().FindAsync([data.AttributionId], cancellationToken) is { } membre)
        {
            db.Set<MembreDirection>().Remove(membre);
        }
    }

    private async Task<EleveConnu> EleveAsync(Guid id, CancellationToken cancellationToken)
    {
        var eleve = await db.Set<EleveConnu>().FindAsync([id], cancellationToken);
        if (eleve is null)
        {
            eleve = new EleveConnu(id);
            db.Set<EleveConnu>().Add(eleve);
        }

        return eleve;
    }
}
