using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Familles;

public sealed class DetecteurFratrieTests
{
    [Fact]
    public void Deux_eleves_qui_partagent_leur_mere_sont_freres_et_soeurs()
    {
        var mere = TuteurId.Nouveau();
        var afiavi = new EleveBuilder().AvecTuteur(mere, LienFamilial.Mere).Construire();
        var koffi = new EleveBuilder().AvecTuteur(mere, LienFamilial.Mere).AvecTuteur(TuteurId.Nouveau(), LienFamilial.Pere).Construire();
        var autre = new EleveBuilder().AvecTuteur(TuteurId.Nouveau(), LienFamilial.Mere).Construire();

        DetecteurFratrie.FratrieDe(afiavi, [afiavi, koffi, autre]).ShouldBe([koffi.Id]);
    }

    [Fact]
    public void Partager_seulement_une_grand_mere_ne_fait_pas_une_fratrie()
    {
        var grandMere = TuteurId.Nouveau();
        var afiavi = new EleveBuilder().AvecTuteur(grandMere, LienFamilial.GrandParent).Construire();
        var cousin = new EleveBuilder().AvecTuteur(grandMere, LienFamilial.GrandParent).Construire();

        DetecteurFratrie.FratrieDe(afiavi, [cousin]).ShouldBeEmpty();
    }

    [Fact]
    public void Un_eleve_d_une_autre_ecole_n_est_jamais_dans_la_fratrie()
    {
        var mere = TuteurId.Nouveau();
        var afiavi = new EleveBuilder().AvecTuteur(mere, LienFamilial.Mere).Construire();
        var ailleurs = new EleveBuilder().DeLEcole(Ecoles.Autre).AvecTuteur(mere, LienFamilial.Mere).Construire();

        DetecteurFratrie.FratrieDe(afiavi, [ailleurs]).ShouldBeEmpty();
    }
}
