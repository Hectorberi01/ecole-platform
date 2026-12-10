using Administratif.Domain.Documents;
using Administratif.Tests.Domain.Builders;

namespace Administratif.Tests.Domain.Documents;

public sealed class DocumentTests
{
    private static readonly Guid Afiavi = Guid.CreateVersion7();

    private static ContenuFige Contenu() =>
        ContenuFige.Depuis([new("eleve", "HOUNGBEDJI Afiavi"), new("classe", "6e A"), new("annee", "2026-2027")]).Value;

    private static Document Certificat() =>
        Document.Delivrer(Ecoles.LesEtoiles, Afiavi, TypeDocument.CertificatScolarite, NumeroDocument.Generer(TypeDocument.CertificatScolarite, 2026, 12), Contenu(), "documents/cs-2026-00012.pdf", Horloge.Au(2026, 10, 1)).Value;

    [Fact]
    public void Le_numero_depend_du_type_de_document()
    {
        NumeroDocument.Generer(TypeDocument.CertificatScolarite, 2026, 12).Valeur.ShouldBe("CS-2026-00012");
        NumeroDocument.Generer(TypeDocument.CertificatRadiation, 2027, 1).Valeur.ShouldBe("CR-2027-00001");
    }

    [Fact]
    public void Delivrer_un_document_leve_DocumentDelivre()
    {
        Certificat().DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<DocumentDelivre>().Numero.ShouldBe("CS-2026-00012");
    }

    [Fact]
    public void Le_contenu_fige_a_une_empreinte_independante_de_l_ordre_des_champs()
    {
        var inverse = ContenuFige.Depuis([new("annee", "2026-2027"), new("classe", "6e A"), new("eleve", "HOUNGBEDJI Afiavi")]).Value;

        inverse.Empreinte.ShouldBe(Contenu().Empreinte);
        inverse.Empreinte.Length.ShouldBe(64);
    }

    [Fact]
    public void Un_contenu_vide_est_refuse()
    {
        ContenuFige.Depuis([new("eleve", " ")]).Error.ShouldBe(DocumentsErrors.ContenuVide);
    }

    [Fact]
    public void Le_QR_authentifie_un_document_tant_qu_il_n_est_pas_annule()
    {
        var document = Certificat();
        var jeton = document.Jeton.Valeur;

        document.EstAuthentique(jeton.ToLowerInvariant()).ShouldBeTrue();
        document.EstAuthentique("FAUX").ShouldBeFalse();
        document.Annuler("Erreur de classe", Horloge.Au(2026, 10, 2)).IsSuccess.ShouldBeTrue();
        document.EstAuthentique(jeton).ShouldBeFalse();
    }

    [Fact]
    public void Un_document_ne_s_annule_qu_une_fois()
    {
        var document = Certificat();
        document.Annuler("Erreur", Horloge.Au(2026, 10, 2)).IsSuccess.ShouldBeTrue();

        document.Annuler("Encore", Horloge.Au(2026, 10, 2)).Error.ShouldBe(DocumentsErrors.DejaAnnule);
        document.DomainEvents.OfType<DocumentAnnule>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Une_demande_est_servie_par_un_document_du_meme_eleve_et_du_meme_type()
    {
        var demande = DemandeDocument.Demander(Ecoles.LesEtoiles, Afiavi, TypeDocument.CertificatScolarite, Guid.CreateVersion7(), Horloge.Au(2026, 9, 30));
        var autreType = DemandeDocument.Demander(Ecoles.LesEtoiles, Afiavi, TypeDocument.AttestationReussite, Guid.CreateVersion7(), Horloge.Au(2026, 9, 30));
        var document = Certificat();

        autreType.Servir(document).Error.ShouldBe(DocumentsErrors.AutreDemande);
        demande.Servir(document).IsSuccess.ShouldBeTrue();
        demande.Statut.ShouldBe(StatutDemande.Delivree);
    }

    [Fact]
    public void Une_demande_refusee_garde_son_motif()
    {
        var demande = DemandeDocument.Demander(Ecoles.LesEtoiles, Afiavi, TypeDocument.CertificatRadiation, Guid.CreateVersion7(), Horloge.Au(2026, 12, 1));

        demande.Refuser("Restitution des manuels en attente").IsSuccess.ShouldBeTrue();

        demande.MotifRefus.ShouldBe("Restitution des manuels en attente");
        demande.Servir(Certificat()).Error.ShouldBe(DocumentsErrors.TransitionInterdite(StatutDemande.Refusee, StatutDemande.Delivree));
    }
}
