using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using Identite.Application.Autorisations;
using Domaine = Identite.Domain;
using V1 = Identite.Contracts.V1;

namespace Identite.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1, écrits dans l'outbox.</summary>
internal sealed class IdentitePublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<Domaine.Tenants.EcoleCreee>,
    IDomainEventHandler<Domaine.Tenants.ParametresEcoleModifies>,
    IDomainEventHandler<Domaine.Tenants.EcoleSuspendue>,
    IDomainEventHandler<Domaine.Tenants.EcoleReactivee>,
    IDomainEventHandler<Domaine.Comptes.UtilisateurCree>,
    IDomainEventHandler<Domaine.Comptes.UtilisateurBloque>,
    IDomainEventHandler<Domaine.Comptes.UtilisateurDebloque>,
    IDomainEventHandler<Domaine.Autorisations.RoleAttribue>,
    IDomainEventHandler<Domaine.Autorisations.RoleRetire>,
    IDomainEventHandler<Domaine.Sessions.SessionRevoquee>
{
    public Task Handle(Domaine.Tenants.EcoleCreee domainEvent, CancellationToken cancellationToken) =>
        Publier(domainEvent.EcoleId.Value, IdentiteEvenements.EcoleCreee, domainEvent.EcoleId.Value, new V1.EcoleCreee(
            domainEvent.EcoleId.Value, domainEvent.GroupeScolaireId?.Value, domainEvent.Nom, domainEvent.TypePeriode.ToString(), domainEvent.OccurredAt));

    public Task Handle(Domaine.Tenants.ParametresEcoleModifies domainEvent, CancellationToken cancellationToken) =>
        Publier(domainEvent.EcoleId.Value, IdentiteEvenements.ParametresEcoleModifies, domainEvent.EcoleId.Value, new V1.ParametresEcoleModifies(
            domainEvent.EcoleId.Value, domainEvent.TypePeriode.ToString(), domainEvent.Bareme, domainEvent.Devise, domainEvent.OccurredAt));

    public Task Handle(Domaine.Tenants.EcoleSuspendue domainEvent, CancellationToken cancellationToken) =>
        Publier(domainEvent.EcoleId.Value, IdentiteEvenements.EcoleSuspendue, domainEvent.EcoleId.Value, new V1.EcoleSuspendue(domainEvent.EcoleId.Value, domainEvent.OccurredAt));

    public Task Handle(Domaine.Tenants.EcoleReactivee domainEvent, CancellationToken cancellationToken) =>
        Publier(domainEvent.EcoleId.Value, IdentiteEvenements.EcoleReactivee, domainEvent.EcoleId.Value, new V1.EcoleReactivee(domainEvent.EcoleId.Value, domainEvent.OccurredAt));

    public Task Handle(Domaine.Comptes.UtilisateurCree domainEvent, CancellationToken cancellationToken) =>
        Publier(TenantEvenement.Plateforme, IdentiteEvenements.UtilisateurCree, domainEvent.UtilisateurId.Value, new V1.UtilisateurCree(
            domainEvent.UtilisateurId.Value, domainEvent.ModeConnexion.ToString(), domainEvent.OccurredAt, domainEvent.Telephone, domainEvent.Email));

    public Task Handle(Domaine.Comptes.UtilisateurBloque domainEvent, CancellationToken cancellationToken) =>
        Publier(TenantEvenement.Plateforme, IdentiteEvenements.UtilisateurBloque, domainEvent.UtilisateurId.Value, new V1.UtilisateurBloque(domainEvent.UtilisateurId.Value, domainEvent.OccurredAt));

    public Task Handle(Domaine.Comptes.UtilisateurDebloque domainEvent, CancellationToken cancellationToken) =>
        Publier(TenantEvenement.Plateforme, IdentiteEvenements.UtilisateurDebloque, domainEvent.UtilisateurId.Value, new V1.UtilisateurDebloque(domainEvent.UtilisateurId.Value, domainEvent.OccurredAt));

    public Task Handle(Domaine.Autorisations.RoleAttribue domainEvent, CancellationToken cancellationToken) =>
        Publier(domainEvent.EcoleId?.Value ?? TenantEvenement.Plateforme, IdentiteEvenements.RoleAttribue, domainEvent.UtilisateurId.Value, new V1.RoleAttribue(
            domainEvent.UtilisateurId.Value,
            domainEvent.AttributionId.Value,
            NomsDeRoles.Nom(domainEvent.Role),
            domainEvent.EcoleId?.Value,
            domainEvent.ClasseId,
            domainEvent.OccurredAt));

    public Task Handle(Domaine.Autorisations.RoleRetire domainEvent, CancellationToken cancellationToken) =>
        Publier(domainEvent.EcoleId?.Value ?? TenantEvenement.Plateforme, IdentiteEvenements.RoleRetire, domainEvent.UtilisateurId.Value, new V1.RoleRetire(
            domainEvent.UtilisateurId.Value, domainEvent.AttributionId.Value, NomsDeRoles.Nom(domainEvent.Role), domainEvent.EcoleId?.Value, domainEvent.OccurredAt));

    public Task Handle(Domaine.Sessions.SessionRevoquee domainEvent, CancellationToken cancellationToken) =>
        Publier(TenantEvenement.Plateforme, IdentiteEvenements.SessionRevoquee, domainEvent.SessionId.Value, new V1.SessionRevoquee(
            domainEvent.SessionId.Value, domainEvent.UtilisateurId.Value, domainEvent.OccurredAt));

    // Service global : le tenant est l'école concernée, ou la plateforme pour les comptes et sessions.
    private Task Publier<T>(Guid tenant, IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees, tenant);
        return Task.CompletedTask;
    }
}
