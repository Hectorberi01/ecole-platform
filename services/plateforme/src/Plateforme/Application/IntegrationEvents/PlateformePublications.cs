using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using Domaine = Plateforme.Domain;
using V1 = Plateforme.Contracts.V1;

namespace Plateforme.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1, écrits dans l'outbox.</summary>
internal sealed class PlateformePublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<Domaine.EcolesClientes.EcoleProvisionnee>,
    IDomainEventHandler<Domaine.EcolesClientes.EcoleSuspendue>,
    IDomainEventHandler<Domaine.EcolesClientes.EcoleReactivee>,
    IDomainEventHandler<Domaine.EcolesClientes.EcoleResiliee>,
    IDomainEventHandler<Domaine.Abonnements.AbonnementActive>,
    IDomainEventHandler<Domaine.Abonnements.AbonnementSuspendu>,
    IDomainEventHandler<Domaine.Abonnements.AbonnementRenouvele>,
    IDomainEventHandler<Domaine.FacturationSaas.FactureSaasEmise>,
    IDomainEventHandler<Domaine.FacturationSaas.FactureSaasPayee>,
    IDomainEventHandler<Domaine.FacturationSaas.FactureSaasEnRetard>,
    IDomainEventHandler<Domaine.CreditsSms.CreditsSmsAchetes>,
    IDomainEventHandler<Domaine.CreditsSms.SeuilCreditsSmsAtteint>,
    IDomainEventHandler<Domaine.Support.AccesAssistanceAccorde>,
    IDomainEventHandler<Domaine.Support.AccesAssistanceRevoque>
{
    public Task Handle(Domaine.EcolesClientes.EcoleProvisionnee e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.EcoleProvisionnee, e.EcoleId.Value, new V1.EcoleProvisionnee(e.EcoleId.Value, e.Nom, e.Ville, e.Pays, e.OccurredAt, e.GroupeScolaire));

    public Task Handle(Domaine.EcolesClientes.EcoleSuspendue e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.EcoleSuspendue, e.EcoleId.Value, new V1.EcoleSuspendue(e.EcoleId.Value, e.OccurredAt));

    public Task Handle(Domaine.EcolesClientes.EcoleReactivee e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.EcoleReactivee, e.EcoleId.Value, new V1.EcoleReactivee(e.EcoleId.Value, e.OccurredAt));

    public Task Handle(Domaine.EcolesClientes.EcoleResiliee e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.EcoleResiliee, e.EcoleId.Value, new V1.EcoleResiliee(e.EcoleId.Value, e.OccurredAt));

    public Task Handle(Domaine.Abonnements.AbonnementActive e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.AbonnementActive, e.AbonnementId.Value, new V1.AbonnementActive(
            e.AbonnementId.Value, e.EcoleId.Value, e.OffreId.Value, e.PrixParEleve.Amount, e.PrixParEleve.Currency, e.QuotaSmsMensuel, e.Debut, e.Fin, e.OccurredAt));

    public Task Handle(Domaine.Abonnements.AbonnementSuspendu e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.AbonnementSuspendu, e.AbonnementId.Value, new V1.AbonnementSuspendu(e.AbonnementId.Value, e.EcoleId.Value, e.OccurredAt));

    public Task Handle(Domaine.Abonnements.AbonnementRenouvele e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.AbonnementRenouvele, e.AbonnementId.Value, new V1.AbonnementRenouvele(e.AbonnementId.Value, e.EcoleId.Value, e.Debut, e.Fin, e.OccurredAt, e.QuotaSmsMensuel));

    public Task Handle(Domaine.FacturationSaas.FactureSaasEmise e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.FactureSaasEmise, e.FactureSaasId.Value, new V1.FactureSaasEmise(
            e.FactureSaasId.Value, e.EcoleId.Value, e.Numero, e.Montant.Amount, e.Montant.Currency, e.Echeance, e.OccurredAt));

    public Task Handle(Domaine.FacturationSaas.FactureSaasPayee e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.FactureSaasPayee, e.FactureSaasId.Value, new V1.FactureSaasPayee(e.FactureSaasId.Value, e.EcoleId.Value, e.OccurredAt));

    public Task Handle(Domaine.FacturationSaas.FactureSaasEnRetard e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.FactureSaasEnRetard, e.FactureSaasId.Value, new V1.FactureSaasEnRetard(
            e.FactureSaasId.Value, e.EcoleId.Value, e.ResteDu.Amount, e.ResteDu.Currency, e.OccurredAt));

    public Task Handle(Domaine.CreditsSms.CreditsSmsAchetes e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.CreditsSmsAchetes, e.PortefeuilleSmsId.Value, new V1.CreditsSmsAchetes(
            e.PortefeuilleSmsId.Value, e.EcoleId.Value, e.Credits, e.Solde, e.OccurredAt));

    public Task Handle(Domaine.CreditsSms.SeuilCreditsSmsAtteint e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.SeuilCreditsSmsAtteint, e.PortefeuilleSmsId.Value, new V1.SeuilCreditsSmsAtteint(
            e.PortefeuilleSmsId.Value, e.EcoleId.Value, e.Solde, e.OccurredAt));

    public Task Handle(Domaine.Support.AccesAssistanceAccorde e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.AccesAssistanceAccorde, e.AccesAssistanceId.Value, new V1.AccesAssistanceAccorde(
            e.AccesAssistanceId.Value, e.EcoleId.Value, e.Agent, e.Debut, e.Fin));

    public Task Handle(Domaine.Support.AccesAssistanceRevoque e, CancellationToken cancellationToken) =>
        Publier(e.EcoleId.Value, PlateformeEvenements.AccesAssistanceRevoque, e.AccesAssistanceId.Value, new V1.AccesAssistanceRevoque(e.AccesAssistanceId.Value, e.EcoleId.Value, e.OccurredAt));

    // Le tenant est l'école concernée : l'administrateur plateforme agit hors de tout tenant.
    private Task Publier<T>(Guid ecole, IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees, ecole);
        return Task.CompletedTask;
    }
}
