using Administratif.Application;
using Administratif.Application.Cartes.Commands.EmettreCarteEleve;
using Administratif.Application.Cartes.Commands.RevoquerCarte;
using Administratif.Application.Cartes.Queries.CartesAnnee;
using Administratif.Application.Documents.Commands.AnnulerDocument;
using Administratif.Application.Documents.Commands.DelivrerDocument;
using Administratif.Application.Documents.Commands.DemanderDocument;
using Administratif.Application.Documents.Commands.RefuserDemande;
using Administratif.Application.Documents.Queries.DocumentsEleve;
using Administratif.Application.Documents.Queries.RegistreDocuments;
using Administratif.Application.Documents.Queries.TelechargerDocument;
using Administratif.Application.Documents.Queries.VerifierDocument;
using Administratif.Application.Echanges;
using Administratif.Application.Examens.Commands.CloreListeCandidats;
using Administratif.Application.Examens.Commands.EnregistrerResultats;
using Administratif.Application.Examens.Commands.InscrireCandidat;
using Administratif.Application.Examens.Commands.OuvrirSessionExamen;
using Administratif.Application.Examens.Queries.ListeCandidats;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using V1 = Administratif.Contracts.V1;

namespace Administratif.Tests.Application;

public sealed class DocumentsTests : IDisposable
{
    private static readonly Guid Ecole = Guid.CreateVersion7();
    private static readonly Guid Afi = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = new(s => s.AddAdministratifApplication(), AdministratifDeTest.Ports, AdministratifDeTest.Maintenant);

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Un_document_delivre_se_verifie_publiquement_puis_apparait_annule()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        var demande = (await _app.Envoyer(new DemanderDocumentCommand(Afi, TypeDocumentDto.CertificatScolarite))).Value;
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        var numero = (await _app.Envoyer(new DelivrerDocumentCommand(demande))).Value;

        var document = _app.Service<DocumentsEnMemoire>().Tous.Single();
        _app.Service<StockageEnMemoire>().Fichiers.ShouldBeEmpty();
        var delivre = _app.Publicateur.De<Administratif.Contracts.V1.DocumentDelivre>().ShouldHaveSingleItem();
        await Recevoir(delivre);
        await Recevoir(delivre);
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        (await _app.Envoyer(new TelechargerDocumentQuery(document.Id.Value))).Value.Nom.ShouldBe($"{numero}.pdf");
        _app.Service<StockageEnMemoire>().Fichiers.Keys.ShouldHaveSingleItem().ShouldEndWith($"{numero}.pdf");
        _app.Utilisateur.Devient(null);
        (await _app.Envoyer(new VerifierDocumentQuery(document.Jeton.Valeur))).Value.Annule.ShouldBeFalse();
        (await _app.Envoyer(new VerifierDocumentQuery("faux"))).Error.ShouldBe(AdministratifErrors.DocumentIntrouvable);

        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new AnnulerDocumentCommand(document.Id.Value, "Erreur de nom"))).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(null);
        (await _app.Envoyer(new VerifierDocumentQuery(document.Jeton.Valeur))).Value.Annule.ShouldBeTrue();
    }

    [Fact]
    public async Task Le_parent_suit_ses_demandes_et_les_documents_delivres()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        var demande = (await _app.Envoyer(new DemanderDocumentCommand(Afi, TypeDocumentDto.CertificatScolarite))).Value;
        (await _app.Envoyer(new DocumentsEleveQuery(Afi))).Value.Demandes.ShouldHaveSingleItem().Statut.ShouldBe("EnAttente");
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        var numero = (await _app.Envoyer(new DelivrerDocumentCommand(demande))).Value;

        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        var dossier = (await _app.Envoyer(new DocumentsEleveQuery(Afi))).Value;

        var document = dossier.Documents.ShouldHaveSingleItem();
        document.Numero.ShouldBe(numero);
        dossier.Demandes.ShouldHaveSingleItem().DocumentId.ShouldBe(document.Id);
        (await _app.Envoyer(new DocumentsEleveQuery(Guid.CreateVersion7()))).Value.Documents.ShouldBeEmpty();
    }

    [Fact]
    public async Task Le_secretariat_voit_le_registre_refuse_une_demande_et_revoque_une_carte()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        var parent = (await _app.Envoyer(new DemanderDocumentCommand(Afi, TypeDocumentDto.CertificatScolarite))).Value;
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        var guichet = (await _app.Envoyer(new DemanderDocumentCommand(Afi, TypeDocumentDto.AttestationFrequentation))).Value;
        await _app.Envoyer(new DelivrerDocumentCommand(guichet));

        (await _app.Envoyer(new RefuserDemandeCommand(parent, "Frais de scolarité impayés"))).IsSuccess.ShouldBeTrue();

        var registre = (await _app.Envoyer(new RegistreDocumentsQuery())).Value;
        registre.Demandes.Select(d => (d.ParLaFamille, d.Statut)).ShouldBe([(true, "Refusee"), (false, "Delivree")], ignoreOrder: true);
        registre.Documents.ShouldHaveSingleItem().EleveId.ShouldBe(Afi);

        var annee = Guid.CreateVersion7();
        await _app.Envoyer(new EmettreCarteEleveCommand(Afi, annee, "photos/afi.png"));
        (await _app.Envoyer(new RevoquerCarteCommand(Afi, annee))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new CartesAnneeQuery(annee))).Value.ShouldHaveSingleItem().Statut.ShouldBe("Revoquee");
    }

    [Fact]
    public async Task La_reinscription_rejoint_le_dossier_archive()
    {
        await Recevoir(new Scolarite.Contracts.V1.EleveInscrit(Afi, Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), false, _app.Horloge.GetUtcNow()));
        var reinscrit = new Scolarite.Contracts.V1.EleveReinscrit(Afi, Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), _app.Horloge.GetUtcNow());
        await Recevoir(reinscrit);
        await Recevoir(reinscrit);

        _app.Publicateur.De<V1.DossierArchiveMisAJour>().Last().NombreElements.ShouldBe(2);
    }

    [Fact]
    public async Task Le_depart_par_transfert_est_archive_avec_un_certificat_de_radiation()
    {
        await Recevoir(new Scolarite.Contracts.V1.EleveInscrit(Afi, Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), false, _app.Horloge.GetUtcNow()));
        await Recevoir(new Scolarite.Contracts.V1.EleveTransfere(Guid.CreateVersion7(), Guid.CreateVersion7(), Ecole, Afi, _app.Horloge.GetUtcNow()));

        _app.Publicateur.De<V1.DocumentDelivre>().ShouldHaveSingleItem().Type.ShouldBe("CertificatRadiation");
        _app.Publicateur.De<V1.DossierArchiveMisAJour>().Last().NombreElements.ShouldBe(2);
    }

    [Fact]
    public async Task Les_candidats_inscrits_recoivent_leurs_resultats()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        var session = (await _app.Envoyer(new OuvrirSessionExamenCommand(TypeExamenDto.Bepc, 2027, new DateOnly(2027, 1, 31)))).Value;
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        (await _app.Envoyer(new InscrireCandidatCommand(session, Afi, "Troisieme"))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new CloreListeCandidatsCommand(session))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.CandidatsInscrits>().ShouldHaveSingleItem().NombreCandidats.ShouldBe(1);

        (await _app.Envoyer(new EnregistrerResultatsCommand(session, [new ResultatSaisi(Afi, 12.5m)]))).Value.ShouldBe(1);

        (await _app.Envoyer(new ListeCandidatsQuery(session))).Value.ShouldHaveSingleItem().Admis.ShouldBe(true);
        _app.Publicateur.De<V1.ResultatExamenEnregistre>().ShouldHaveSingleItem().Admis.ShouldBeTrue();
    }

    [Fact]
    public async Task Les_resultats_donnent_admission_et_mention_et_une_saisie_en_double_est_refusee()
    {
        var (kossi, yao) = (Guid.CreateVersion7(), Guid.CreateVersion7());
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        var session = (await _app.Envoyer(new OuvrirSessionExamenCommand(TypeExamenDto.Bepc, 2027, new DateOnly(2027, 1, 31)))).Value;
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        foreach (var eleve in new[] { Afi, kossi, yao })
        {
            (await _app.Envoyer(new InscrireCandidatCommand(session, eleve, "Troisieme"))).IsSuccess.ShouldBeTrue();
        }

        (await _app.Envoyer(new CloreListeCandidatsCommand(session))).IsSuccess.ShouldBeTrue();
        await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(new EnregistrerResultatsCommand(session, [new ResultatSaisi(Afi, 12m), new ResultatSaisi(Afi, 9m)])));

        (await _app.Envoyer(new EnregistrerResultatsCommand(session, [new ResultatSaisi(Afi, 16m), new ResultatSaisi(kossi, 10m), new ResultatSaisi(yao, 9.99m)]))).Value.ShouldBe(3);

        var resultats = _app.Publicateur.De<V1.ResultatExamenEnregistre>().ToDictionary(r => r.EleveId);
        (resultats[Afi].Admis, resultats[Afi].Mention).ShouldBe((true, "Tres bien"));
        (resultats[kossi].Admis, resultats[kossi].Mention).ShouldBe((true, "Passable"));
        (resultats[yao].Admis, resultats[yao].Mention).ShouldBe((false, null));
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
