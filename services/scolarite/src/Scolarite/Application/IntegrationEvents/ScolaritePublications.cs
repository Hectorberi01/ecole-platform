using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using Scolarite.Application.Abstractions;
using D = Scolarite.Domain;
using V1 = Scolarite.Contracts.V1;

namespace Scolarite.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1 (sans état civil), écrits dans l'outbox.</summary>
internal sealed class ScolaritePublications(IIntegrationEventPublisher publicateur, ITuteurRepository tuteurs, IEleveRepository eleves) :
    IDomainEventHandler<D.Eleves.EleveCree>,
    IDomainEventHandler<D.Eleves.EtatCivilCorrige>,
    IDomainEventHandler<D.Familles.TuteurRattache>,
    IDomainEventHandler<D.Familles.TuteurDetache>,
    IDomainEventHandler<D.Familles.TelephoneTuteurChange>,
    IDomainEventHandler<D.Inscriptions.InscriptionDemandee>,
    IDomainEventHandler<D.Inscriptions.EleveInscrit>,
    IDomainEventHandler<D.Inscriptions.EleveReinscrit>,
    IDomainEventHandler<D.Inscriptions.InscriptionAnnulee>,
    IDomainEventHandler<D.Inscriptions.InscriptionTransferee>,
    IDomainEventHandler<D.Inscriptions.EleveChangeDeClasse>,
    IDomainEventHandler<D.Referentiel.ClasseCreee>,
    IDomainEventHandler<D.Referentiel.ClasseFermee>,
    IDomainEventHandler<D.Referentiel.AnneeScolaireOuverte>,
    IDomainEventHandler<D.Referentiel.AnneeScolaireCloturee>,
    IDomainEventHandler<D.Mobilite.TransfertDemande>,
    IDomainEventHandler<D.Mobilite.TransfertConsenti>,
    IDomainEventHandler<D.Mobilite.TransfertAccepte>,
    IDomainEventHandler<D.Mobilite.TransfertDiffere>,
    IDomainEventHandler<D.Mobilite.EleveLibere>,
    IDomainEventHandler<D.Mobilite.DossierTransfere>,
    IDomainEventHandler<D.Mobilite.EleveTransfere>,
    IDomainEventHandler<D.Mobilite.EleveAccueilliParTransfert>,
    IDomainEventHandler<D.Mobilite.TransfertAnnule>
{
    public Task Handle(D.Eleves.EleveCree e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EleveCree, e.EleveId.Value, new V1.EleveCree(e.EleveId.Value, e.IdentiteEleveId.Value, e.Matricule, e.OccurredAt, e.Nom, e.Prenoms));

    public Task Handle(D.Eleves.EtatCivilCorrige e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EtatCivilCorrige, e.EleveId.Value, new V1.EtatCivilCorrige(e.EleveId.Value, e.OccurredAt, e.Nom, e.Prenoms));

    /// <summary>Nom et téléphone du tuteur : Identite en fait le compte parent.</summary>
    public async Task Handle(D.Familles.TuteurRattache e, CancellationToken cancellationToken)
    {
        var tuteur = await tuteurs.GetAsync(e.TuteurId, cancellationToken)
            ?? throw new InvalidOperationException($"Tuteur {e.TuteurId.Value} introuvable à la publication.");
        await Publier(ScolariteEvenements.TuteurRattache, e.EleveId.Value, new V1.TuteurRattache(
            e.EleveId.Value, e.TuteurId.Value, e.Lien.ToString(), $"{tuteur.Prenoms} {tuteur.Nom}", tuteur.Telephone.Numero, e.OccurredAt));
    }

    public async Task Handle(D.Familles.TuteurDetache e, CancellationToken cancellationToken)
    {
        var tuteur = await tuteurs.GetAsync(e.TuteurId, cancellationToken);
        await Publier(ScolariteEvenements.TuteurDetache, e.EleveId.Value, new V1.TuteurDetache(e.EleveId.Value, e.TuteurId.Value, e.OccurredAt, tuteur?.Utilisateur));
    }

    /// <summary>Nouveau numéro : pour chaque élève du tuteur, l'ancien compte est détaché puis le numéro rattaché (comme un nouveau tuteur).</summary>
    public async Task Handle(D.Familles.TelephoneTuteurChange e, CancellationToken cancellationToken)
    {
        var tuteur = await tuteurs.GetAsync(e.TuteurId, cancellationToken)
            ?? throw new InvalidOperationException($"Tuteur {e.TuteurId.Value} introuvable à la publication.");
        foreach (var eleve in await eleves.DuTuteurAsync(e.TuteurId, cancellationToken))
        {
            var lien = eleve.Tuteurs.Single(t => t.Id == e.TuteurId).Lien;
            await Publier(ScolariteEvenements.TuteurDetache, eleve.Id.Value, new V1.TuteurDetache(eleve.Id.Value, e.TuteurId.Value, e.OccurredAt, e.AncienCompte));
            await Publier(ScolariteEvenements.TuteurRattache, eleve.Id.Value, new V1.TuteurRattache(
                eleve.Id.Value, e.TuteurId.Value, lien.ToString(), $"{tuteur.Prenoms} {tuteur.Nom}", tuteur.Telephone.Numero, e.OccurredAt));
        }
    }

    public Task Handle(D.Inscriptions.InscriptionDemandee e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.InscriptionDemandee, e.InscriptionId.Value, new V1.InscriptionDemandee(
            e.InscriptionId.Value, e.EleveId.Value, e.ClasseId.Value, e.AnneeScolaireId.Value, e.Type.ToString(), e.OccurredAt));

    public Task Handle(D.Inscriptions.EleveInscrit e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EleveInscrit, e.InscriptionId.Value, new V1.EleveInscrit(
            e.EleveId.Value, e.InscriptionId.Value, e.ClasseId.Value, e.AnneeScolaireId.Value, e.ParTransfert, e.OccurredAt));

    public Task Handle(D.Inscriptions.EleveReinscrit e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EleveReinscrit, e.InscriptionId.Value, new V1.EleveReinscrit(
            e.EleveId.Value, e.InscriptionId.Value, e.ClasseId.Value, e.AnneeScolaireId.Value, e.OccurredAt));

    public Task Handle(D.Inscriptions.InscriptionAnnulee e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.InscriptionAnnulee, e.InscriptionId.Value, new V1.InscriptionAnnulee(
            e.InscriptionId.Value, e.EleveId.Value, e.AnneeScolaireId.Value, e.EtaitValidee, e.OccurredAt));

    public Task Handle(D.Inscriptions.InscriptionTransferee e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.InscriptionTransferee, e.InscriptionId.Value, new V1.InscriptionTransferee(
            e.InscriptionId.Value, e.EleveId.Value, e.ClasseId.Value, e.OccurredAt));

    public Task Handle(D.Inscriptions.EleveChangeDeClasse e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EleveChangeDeClasse, e.InscriptionId.Value, new V1.EleveChangeDeClasse(
            e.InscriptionId.Value, e.EleveId.Value, e.AncienneClasseId.Value, e.NouvelleClasseId.Value, e.OccurredAt));

    public Task Handle(D.Referentiel.ClasseCreee e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.ClasseCreee, e.ClasseId.Value, new V1.ClasseCreee(
            e.ClasseId.Value, e.AnneeScolaireId.Value, e.Niveau.ToString(), e.Serie?.ToString(), e.Nom, e.Capacite));

    public Task Handle(D.Referentiel.ClasseFermee e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.ClasseFermee, e.ClasseId.Value, new V1.ClasseFermee(e.ClasseId.Value, e.OccurredAt));

    public Task Handle(D.Referentiel.AnneeScolaireOuverte e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.AnneeScolaireOuverte, e.AnneeScolaireId.Value, new V1.AnneeScolaireOuverte(e.AnneeScolaireId.Value, e.Libelle, e.Debut, e.Fin, e.DebutsPeriodes));

    public Task Handle(D.Referentiel.AnneeScolaireCloturee e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.AnneeScolaireCloturee, e.AnneeScolaireId.Value, new V1.AnneeScolaireCloturee(e.AnneeScolaireId.Value, e.OccurredAt));

    public Task Handle(D.Mobilite.TransfertDemande e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.TransfertDemande, e.DemandeTransfertId.Value, new V1.TransfertDemande(
            e.DemandeTransfertId.Value, e.IdentiteEleveId.Value, e.EcoleOrigine.Value, e.EcoleAccueil.Value, e.OccurredAt));

    public Task Handle(D.Mobilite.TransfertConsenti e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.TransfertConsenti, e.DemandeTransfertId.Value, new V1.TransfertConsenti(e.DemandeTransfertId.Value, e.Automatique, e.OccurredAt));

    public Task Handle(D.Mobilite.TransfertAccepte e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.TransfertAccepte, e.DemandeTransfertId.Value, new V1.TransfertAccepte(
            e.DemandeTransfertId.Value, e.EcoleAccueil.Value, e.ClasseAccueil.Value, e.OccurredAt));

    public Task Handle(D.Mobilite.TransfertDiffere e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.TransfertDiffere, e.DemandeTransfertId.Value, new V1.TransfertDiffere(e.DemandeTransfertId.Value, e.OccurredAt));

    public Task Handle(D.Mobilite.EleveLibere e, CancellationToken cancellationToken) =>
        // Au nom de l'école d'origine, quelle que soit l'école qui libère (même groupe : l'accueil).
        Publier(ScolariteEvenements.EleveLibere, e.DemandeTransfertId.Value, new V1.EleveLibere(e.DemandeTransfertId.Value, e.EcoleOrigine.Value, e.Automatique, e.OccurredAt), e.EcoleOrigine.Value);

    public Task Handle(D.Mobilite.DossierTransfere e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.DossierTransfere, e.DemandeTransfertId.Value, new V1.DossierTransfere(
            e.DemandeTransfertId.Value, e.Elements.Select(x => x.ToString()).ToList(), e.OccurredAt), e.EcoleAccueil.Value);

    public Task Handle(D.Mobilite.EleveTransfere e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EleveTransfere, e.DemandeTransfertId.Value, new V1.EleveTransfere(
            e.DemandeTransfertId.Value, e.IdentiteEleveId.Value, e.EcoleOrigine.Value, e.EleveOrigine.Value, e.OccurredAt));

    public Task Handle(D.Mobilite.EleveAccueilliParTransfert e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.EleveAccueilliParTransfert, e.DemandeTransfertId.Value, new V1.EleveAccueilliParTransfert(
            e.DemandeTransfertId.Value, e.IdentiteEleveId.Value, e.EcoleAccueil.Value, e.EleveAccueil.Value, e.OccurredAt));

    public Task Handle(D.Mobilite.TransfertAnnule e, CancellationToken cancellationToken) =>
        Publier(ScolariteEvenements.TransfertAnnule, e.DemandeTransfertId.Value, new V1.TransfertAnnule(e.DemandeTransfertId.Value, e.OccurredAt));

    /// <summary>Tenant : celui de la requête, sauf étape de transfert destinée à l'autre école.</summary>
    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees, Guid? tenant = null)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees, tenant);
        return Task.CompletedTask;
    }
}
