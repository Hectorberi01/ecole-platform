using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;
using Scolarite.Domain.Referentiel;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Mobilite;

public sealed class DemandeTransfertTests
{
    private static readonly TimeProvider Temps = Builders.Temps.Au(2027, 1, 6);

    [Fact]
    public void Demander_un_transfert_leve_TransfertDemande()
    {
        var demande = DemandeTransfert.Demander(IdentiteEleveId.Nouveau(), Ecoles.LesEtoiles, EleveId.Nouveau(), Ecoles.Autre, false, Temps).Value;

        demande.Statut.ShouldBe(StatutTransfert.Demande);
        demande.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<TransfertDemande>();
    }

    [Fact]
    public void Demander_un_transfert_vers_la_meme_ecole_echoue()
    {
        DemandeTransfert.Demander(IdentiteEleveId.Nouveau(), Ecoles.LesEtoiles, EleveId.Nouveau(), Ecoles.LesEtoiles, false, Temps).Error
            .ShouldBe(TransfertErrors.MemeEcole);
    }

    [Fact]
    public void Dans_un_meme_groupe_le_consentement_est_automatique()
    {
        var demande = DemandeTransfert.Demander(IdentiteEleveId.Nouveau(), Ecoles.LesEtoiles, EleveId.Nouveau(), Ecoles.Autre, true, Temps).Value;

        demande.Statut.ShouldBe(StatutTransfert.Consenti);
        demande.DomainEvents.OfType<TransfertConsenti>().ShouldHaveSingleItem().Automatique.ShouldBeTrue();
    }

    [Fact]
    public void Dans_un_meme_groupe_l_acceptation_libere_automatiquement_l_eleve()
    {
        var demande = new DemandeTransfertBuilder().DuMemeGroupe().JusquA(StatutTransfert.Consenti).Construire();

        demande.Accepter(ClasseId.Nouveau(), 2, Temps).IsSuccess.ShouldBeTrue();

        demande.Statut.ShouldBe(StatutTransfert.Libere);
        demande.DomainEvents.OfType<EleveLibere>().ShouldHaveSingleItem().Automatique.ShouldBeTrue();
    }

    [Fact]
    public void Accepter_sans_consentement_du_parent_echoue()
    {
        var demande = new DemandeTransfertBuilder().Construire();

        demande.Accepter(ClasseId.Nouveau(), 2, Temps).Error.ShouldBe(TransfertErrors.TransitionInterdite(StatutTransfert.Demande, StatutTransfert.Accepte));
    }

    [Fact]
    public void Accepter_sans_place_dans_la_classe_echoue()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.Consenti).Construire();

        demande.Accepter(ClasseId.Nouveau(), 0, Temps).Error.ShouldBe(TransfertErrors.PasDePlace);
    }

    [Fact]
    public void Differer_puis_liberer_l_eleve()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.Accepte).Construire();

        demande.Differer(MotifReport.Depuis("Fournitures du laboratoire à restituer").Value, Temps).IsSuccess.ShouldBeTrue();
        demande.Liberer(Temps).IsSuccess.ShouldBeTrue();

        demande.Statut.ShouldBe(StatutTransfert.Libere);
        demande.MotifReport!.Texte.ShouldBe("Fournitures du laboratoire à restituer");
    }

    [Fact]
    public void Un_motif_de_report_qui_cite_un_montant_est_refuse()
    {
        MotifReport.Depuis("Reste 25 000 FCFA à payer").Error.ShouldBe(TransfertErrors.MotifReportAvecMontant);
    }

    [Fact]
    public void Le_parcours_complet_aboutit_a_l_accueil_dans_la_nouvelle_ecole()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.Transfere).Construire();
        var eleveAccueil = EleveId.Nouveau();

        demande.ConfirmerAccueil(eleveAccueil, Temps).IsSuccess.ShouldBeTrue();

        demande.Statut.ShouldBe(StatutTransfert.Accueilli);
        demande.EleveAccueil.ShouldBe(eleveAccueil);
        demande.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EleveAccueilliParTransfert>();
    }

    [Fact]
    public void Confirmer_l_accueil_avant_la_cloture_a_l_origine_echoue()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.DossierTransfere).Construire();

        demande.ConfirmerAccueil(EleveId.Nouveau(), Temps).Error
            .ShouldBe(TransfertErrors.TransitionInterdite(StatutTransfert.DossierTransfere, StatutTransfert.Accueilli));
    }

    [Fact]
    public void Annuler_apres_la_liberation_echoue()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.Libere).Construire();

        demande.Annuler("Changement d'avis", Temps).Error.ShouldBe(TransfertErrors.TransitionInterdite(StatutTransfert.Libere, StatutTransfert.Annule));
    }

    [Fact]
    public void Annuler_avant_la_liberation_leve_TransfertAnnule()
    {
        var demande = new DemandeTransfertBuilder().JusquA(StatutTransfert.Accepte).Construire();

        demande.Annuler("Changement d'avis", Temps).IsSuccess.ShouldBeTrue();

        demande.Statut.ShouldBe(StatutTransfert.Annule);
    }

    [Fact]
    public void Un_dossier_sans_etat_civil_est_refuse()
    {
        DossierTransfert.Composer([ElementDossier.BulletinsPublies]).Error.ShouldBe(TransfertErrors.DossierSansEtatCivil);
    }

    [Theory]
    [InlineData("Paiement")]
    [InlineData("Impaye")]
    [InlineData("Sanction")]
    [InlineData("Medical")]
    public void Aucun_element_financier_disciplinaire_ou_medical_ne_peut_etre_transfere(string interdit)
    {
        Enum.GetNames<ElementDossier>().ShouldNotContain(nom => nom.Contains(interdit, StringComparison.OrdinalIgnoreCase));
    }
}
