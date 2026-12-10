using Scolarite.Domain.Referentiel;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Referentiel;

public sealed class OuvertureAnneeScolaireTests
{
    [Fact]
    public void Ouvrir_quand_une_autre_annee_est_ouverte_echoue()
    {
        var ouverte = new AnneeScolaireBuilder().Ouverte().Construire();
        var suivante = new AnneeScolaireBuilder().Construire();

        OuvertureAnneeScolaire.Ouvrir(suivante, [ouverte, suivante], Temps.Au(2026, 9, 1)).Error.ShouldBe(AnneeScolaireErrors.UneAutreAnneeEstOuverte);
    }

    [Fact]
    public void Ouvrir_quand_les_autres_annees_sont_cloturees_reussit()
    {
        var cloturee = new AnneeScolaireBuilder().Cloturee().Construire();
        var suivante = new AnneeScolaireBuilder().Construire();

        OuvertureAnneeScolaire.Ouvrir(suivante, [cloturee, suivante], Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Comparer_avec_les_annees_d_une_autre_ecole_est_un_bug()
    {
        var annee = new AnneeScolaireBuilder().Construire();
        var autreEcole = new AnneeScolaireBuilder().DeLEcole(Ecoles.Autre).Construire();

        Should.Throw<ArgumentException>(() => OuvertureAnneeScolaire.Ouvrir(annee, [autreEcole], Temps.Au(2026, 9, 1)));
    }
}
