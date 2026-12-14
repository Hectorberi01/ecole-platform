using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Identite.Application.Autorisations.Commands.AttribuerRolePoste;
using Identite.Application.Autorisations.Commands.RetirerRolesPoste;
using Identite.Application.Comptes.Commands.DetacherEnfant;
using Identite.Application.Comptes.Commands.RattacherParent;
using Identite.Application.Comptes.Commands.RetirerEnfantDuCompte;
using Identite.Application.Ecoles.Commands.CreerEcole;
using Identite.Application.Ecoles.Commands.ReactiverEcole;
using Identite.Application.Ecoles.Commands.SuspendreEcole;
using Plateforme.Contracts.V1;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Identite.Application.IntegrationEvents;

/// <summary>Événements entrants traduits en commandes internes (l'inbox garantit un seul traitement).</summary>
internal sealed class EvenementsEntrants(ISender sender) :
    IIntegrationEventHandler<EcoleProvisionnee>,
    IIntegrationEventHandler<TuteurRattache>,
    IIntegrationEventHandler<TuteurDetache>,
    IIntegrationEventHandler<PersonnelEmbauche>,
    IIntegrationEventHandler<PersonnelSorti>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<EcoleSuspendue>,
    IIntegrationEventHandler<EcoleReactivee>,
    IIntegrationEventHandler<EcoleResiliee>
{
    public const string MotifSuspension = "Suspendue par la plateforme (abonnement).";
    public const string MotifResiliation = "Abonnement résilié.";

    public async Task HandleAsync(EcoleProvisionnee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new CreerEcoleCommand(data.EcoleId, data.Nom, data.GroupeScolaireId), cancellationToken)).LeverSiEchec(nameof(EcoleProvisionnee));
    }

    public async Task HandleAsync(TuteurRattache data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        var commande = new RattacherParentCommand(context.TenantId, data.EleveId, data.TuteurId, data.NomTuteur, data.Telephone);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(TuteurRattache));
    }

    /// <summary>Tuteur retiré de l'élève (ou nouveau numéro) : son compte ne suit plus l'élève. Sans compte, rien à faire.</summary>
    public async Task HandleAsync(TuteurDetache data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        if (data.CompteId is { } compte)
        {
            (await sender.Send(new RetirerEnfantDuCompteCommand(context.TenantId, data.EleveId, compte), cancellationToken)).LeverSiEchec(nameof(TuteurDetache));
        }
    }

    /// <summary>Sans compte lié (UtilisateurId nul), rien à faire ici : le compte du personnel est créé à part.</summary>
    public async Task HandleAsync(PersonnelEmbauche data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        if (data.UtilisateurId is not { } utilisateur)
        {
            return;
        }

        (await sender.Send(new AttribuerRolePosteCommand(context.TenantId, utilisateur, data.TypePoste), cancellationToken)).LeverSiEchec(nameof(PersonnelEmbauche));
    }

    public async Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new DetacherEnfantCommand(data.EcoleOrigineId, data.EleveOrigineId), cancellationToken)).LeverSiEchec(nameof(EleveTransfere));
    }

    /// <summary>Départ : les rôles de poste dans l'école sont retirés. Sans compte lié, rien à faire.</summary>
    public async Task HandleAsync(PersonnelSorti data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(context);
        if (data.UtilisateurId is not { } utilisateur)
        {
            return;
        }

        (await sender.Send(new RetirerRolesPosteCommand(context.TenantId, utilisateur), cancellationToken)).LeverSiEchec(nameof(PersonnelSorti));
    }

    public async Task HandleAsync(EcoleSuspendue data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new SuspendreEcoleCommand(data.EcoleId, MotifSuspension), cancellationToken)).LeverSiEchec(nameof(EcoleSuspendue));
    }

    public async Task HandleAsync(EcoleResiliee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new SuspendreEcoleCommand(data.EcoleId, MotifResiliation), cancellationToken)).LeverSiEchec(nameof(EcoleResiliee));
    }

    public async Task HandleAsync(EcoleReactivee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new ReactiverEcoleCommand(data.EcoleId), cancellationToken)).LeverSiEchec(nameof(EcoleReactivee));
    }
}
