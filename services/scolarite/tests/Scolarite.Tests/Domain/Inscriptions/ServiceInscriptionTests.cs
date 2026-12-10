using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Inscriptions;

public sealed class ServiceInscriptionTests
{
    private readonly AnneeScolaire _annee = new AnneeScolaireBuilder().Ouverte().Construire();

    [Fact]
    public void Demander_pour_un_nouvel_eleve_cree_une_inscription_Nouvelle()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();

        var inscription = ServiceInscription.Demander(eleve, _annee, classe, [], 0, arriveParTransfert: false, Temps.Au(2026, 9, 2)).Value;

        inscription.Type.ShouldBe(TypeInscription.Nouvelle);
        inscription.Statut.ShouldBe(StatutInscription.Demandee);
        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<InscriptionDemandee>();
    }

    [Fact]
    public void Demander_pour_un_eleve_deja_inscrit_une_annee_precedente_cree_une_Reinscription()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();
        var anneePrecedente = new InscriptionBuilder().Pour(eleve).DansLAnnee(AnneeScolaireId.Nouveau()).Validee().Construire();

        var inscription = ServiceInscription.Demander(eleve, _annee, classe, [anneePrecedente], 0, false, Temps.Au(2026, 9, 2)).Value;

        inscription.Type.ShouldBe(TypeInscription.Reinscription);
    }

    [Fact]
    public void Demander_pour_un_eleve_arrive_par_transfert_cree_une_inscription_Transfert()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();

        ServiceInscription.Demander(eleve, _annee, classe, [], 0, arriveParTransfert: true, Temps.Au(2026, 9, 2)).Value.Type.ShouldBe(TypeInscription.Transfert);
    }

    [Fact]
    public void Un_eleve_deja_scolarise_dans_l_ecole_ne_peut_pas_y_arriver_par_transfert()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();
        var anneePrecedente = new InscriptionBuilder().Pour(eleve).DansLAnnee(AnneeScolaireId.Nouveau()).Validee().Construire();

        ServiceInscription.Demander(eleve, _annee, classe, [anneePrecedente], 0, true, Temps.Au(2026, 9, 2)).Error
            .ShouldBe(InscriptionErrors.TransfertDUnEleveDeLEcole);
    }

    [Fact]
    public void Demander_dans_une_classe_dont_toutes_les_places_sont_reservees_echoue()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).AvecCapacite(30).Construire();

        ServiceInscription.Demander(eleve, _annee, classe, [], 30, false, Temps.Au(2026, 9, 2)).Error.ShouldBe(InscriptionErrors.ClassePleine);
    }

    [Fact]
    public void Demander_une_deuxieme_inscription_la_meme_annee_echoue()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();
        var existante = new InscriptionBuilder().Pour(eleve).Dans(_annee, classe).Construire();

        ServiceInscription.Demander(eleve, _annee, classe, [existante], 1, false, Temps.Au(2026, 9, 2)).Error.ShouldBe(InscriptionErrors.DejaInscritCetteAnnee);
    }

    [Fact]
    public void Redemander_apres_une_annulation_la_meme_annee_reussit()
    {
        var eleve = new EleveBuilder().Construire();
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();
        var annulee = new InscriptionBuilder().Pour(eleve).Dans(_annee, classe).Annulee().Construire();

        ServiceInscription.Demander(eleve, _annee, classe, [annulee], 0, false, Temps.Au(2026, 9, 6)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Demander_dans_une_annee_cloturee_echoue()
    {
        var cloturee = new AnneeScolaireBuilder().Cloturee().Construire();
        var classe = new ClasseBuilder().DeLAnnee(cloturee).Construire();

        ServiceInscription.Demander(new EleveBuilder().Construire(), cloturee, classe, [], 0, false, Temps.Au(2027, 7, 20)).Error
            .ShouldBe(InscriptionErrors.AnneeCloturee);
    }

    [Fact]
    public void Demander_dans_une_classe_d_une_autre_annee_echoue()
    {
        var classe = new ClasseBuilder().Construire();

        ServiceInscription.Demander(new EleveBuilder().Construire(), _annee, classe, [], 0, false, Temps.Au(2026, 9, 2)).Error
            .ShouldBe(InscriptionErrors.ClasseHorsAnnee);
    }

    [Fact]
    public void Demander_dans_une_classe_fermee_echoue()
    {
        var classe = new ClasseBuilder().DeLAnnee(_annee).Fermee().Construire();

        ServiceInscription.Demander(new EleveBuilder().Construire(), _annee, classe, [], 0, false, Temps.Au(2026, 9, 2)).Error
            .ShouldBe(InscriptionErrors.ClasseFermee);
    }

    [Fact]
    public void Melanger_deux_ecoles_est_un_bug()
    {
        var classe = new ClasseBuilder().DeLAnnee(_annee).Construire();
        var eleve = new EleveBuilder().DeLEcole(Ecoles.Autre).Construire();

        Should.Throw<ArgumentException>(() => ServiceInscription.Demander(eleve, _annee, classe, [], 0, false, Temps.Au(2026, 9, 2)));
    }

    [Fact]
    public void Changer_pour_une_classe_pleine_echoue()
    {
        var inscription = new InscriptionBuilder().DansLAnnee(_annee.Id).Validee().Construire();
        var pleine = new ClasseBuilder().DeLAnnee(_annee).AvecCapacite(30).Construire();

        ServiceInscription.ChangerDeClasse(inscription, _annee, pleine, 30, Temps.Au(2026, 10, 1)).Error.ShouldBe(InscriptionErrors.ClassePleine);
    }
}
