using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using D = Finance.Domain;
using V1 = Finance.Contracts.V1;

namespace Finance.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1 (montants en unités de la devise), écrits dans l'outbox.</summary>
internal sealed class FinancePublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<D.Tarification.GrilleTarifairePubliee>,
    IDomainEventHandler<D.Facturation.EcheancierCree>,
    IDomainEventHandler<D.Facturation.EcheanceEnRetard>,
    IDomainEventHandler<D.Facturation.EcheancesAnnulees>,
    IDomainEventHandler<D.Recouvrement.RelanceEnvoyee>,
    IDomainEventHandler<D.Facturation.FraisAjoutes>,
    IDomainEventHandler<D.Encaissement.FraisInscriptionPayes>,
    IDomainEventHandler<D.Encaissement.PaiementRecu>,
    IDomainEventHandler<D.Encaissement.PaiementEchoue>,
    IDomainEventHandler<D.Encaissement.RecuAnnule>,
    IDomainEventHandler<D.Caisse.CaisseOuverte>,
    IDomainEventHandler<D.Caisse.CaisseCloturee>,
    IDomainEventHandler<D.Depenses.DepenseEnregistree>,
    IDomainEventHandler<D.Depenses.BudgetDepasse>,
    IDomainEventHandler<D.GrandLivre.EcritureEnregistree>
{
    public Task Handle(D.Tarification.GrilleTarifairePubliee e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.GrilleTarifairePubliee, e.GrilleTarifaireId.Value, new V1.GrilleTarifairePubliee(
            e.GrilleTarifaireId.Value, e.AnneeScolaireId, e.Niveau, e.TotalObligatoire.Amount, e.TotalObligatoire.Currency, e.OccurredAt));

    public Task Handle(D.Facturation.EcheancierCree e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.EcheancierCree, e.EcheancierId.Value, new V1.EcheancierCree(
            e.EcheancierId.Value, e.EleveId, e.AnneeScolaireId, e.Total.Amount, e.Total.Currency, e.NombreEcheances, e.OccurredAt));

    public Task Handle(D.Facturation.EcheanceEnRetard e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.EcheanceEnRetard, e.EcheancierId.Value, new V1.EcheanceEnRetard(
            e.EcheancierId.Value, e.EcheanceId.Value, e.EleveId, e.Reste.Amount, e.Reste.Currency, e.DateLimite, e.OccurredAt));

    public Task Handle(D.Facturation.EcheancesAnnulees e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.EcheancesAnnulees, e.EcheancierId.Value, new V1.EcheancesAnnulees(
            e.EcheancierId.Value, e.EleveId, e.Nombre, e.MontantAnnule.Amount, e.MontantAnnule.Currency, e.OccurredAt));

    public Task Handle(D.Recouvrement.RelanceEnvoyee e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.RelanceImpayeEnvoyee, e.DossierId.Value, new V1.RelanceImpayeEnvoyee(
            e.DossierId.Value, e.EleveId, e.Reste.Amount, e.Reste.Currency, e.EnRetardDepuis, e.Manuelle, e.OccurredAt));

    public Task Handle(D.Facturation.FraisAjoutes e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.FraisAjoutes, e.EcheancierId.Value, new V1.FraisAjoutes(e.EcheancierId.Value, e.EleveId, e.Montant.Amount, e.Montant.Currency, e.NombreEcheances, e.OccurredAt));

    public Task Handle(D.Encaissement.FraisInscriptionPayes e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.FraisInscriptionPayes, e.EcheancierId.Value, new V1.FraisInscriptionPayes(e.EcheancierId.Value, e.EleveId, e.InscriptionId, e.OccurredAt));

    public Task Handle(D.Encaissement.PaiementRecu e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.PaiementRecu, e.PaiementId.Value, new V1.PaiementRecu(
            e.PaiementId.Value, e.EcheancierId.Value, e.EleveId, e.Montant.Amount, e.Montant.Currency, e.Mode.ToString(), e.Operateur?.ToString(),
            e.ReferenceOperateur, e.NumeroRecu, e.OccurredAt));

    public Task Handle(D.Encaissement.PaiementEchoue e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.PaiementEchoue, e.PaiementId.Value, new V1.PaiementEchoue(e.PaiementId.Value, e.EleveId, e.Raison, e.OccurredAt));

    public Task Handle(D.Encaissement.RecuAnnule e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.RecuAnnule, e.PaiementId.Value, new V1.RecuAnnule(
            e.PaiementId.Value, e.EleveId, e.NumeroRecu, e.Montant.Amount, e.Montant.Currency, e.Mode.ToString(), e.OccurredAt));

    public Task Handle(D.Caisse.CaisseOuverte e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.CaisseOuverte, e.SessionId.Value, new V1.CaisseOuverte(
            e.SessionId.Value, e.Poste, e.Caissier, e.FondInitial.Amount, e.FondInitial.Currency, e.OccurredAt));

    public Task Handle(D.Caisse.CaisseCloturee e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.CaisseCloturee, e.SessionId.Value, new V1.CaisseCloturee(
            e.SessionId.Value, e.Poste, e.Attendu.Amount, e.Compte.Amount, e.Ecart.Amount, e.Attendu.Currency, e.OccurredAt));

    public Task Handle(D.Depenses.DepenseEnregistree e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.DepenseEnregistree, e.DepenseId.Value, new V1.DepenseEnregistree(
            e.DepenseId.Value, e.Categorie.ToString(), e.Montant.Amount, e.Montant.Currency, e.Date));

    public Task Handle(D.Depenses.BudgetDepasse e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.BudgetDepasse, e.BudgetId.Value, new V1.BudgetDepasse(
            e.BudgetId.Value, e.Categorie.ToString(), e.Plafond.Amount, e.Consomme.Amount, e.Plafond.Currency, e.OccurredAt));

    public Task Handle(D.GrandLivre.EcritureEnregistree e, CancellationToken cancellationToken) =>
        Publier(FinanceEvenements.EcritureEnregistree, e.EcritureId.Value, new V1.EcritureEnregistree(
            e.EcritureId.Value, e.Date, e.Montant.Amount, e.Montant.Currency, e.Reference));

    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees);
        return Task.CompletedTask;
    }
}
