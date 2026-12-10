using Scolarite.Domain.Mobilite;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Mobilite;

public sealed class DetecteurDoublonTests
{
    private static readonly DateOnly Naissance = new(2014, 3, 12);

    [Fact]
    public void L_empreinte_ignore_la_casse_les_accents_et_les_espaces()
    {
        var telephone = TuteurBuilder.Telephone("0197000001");

        EmpreinteDedoublonnage.Calculer("Houngbédji", "Afiavi  Rose", Naissance, telephone)
            .ShouldBe(EmpreinteDedoublonnage.Calculer(" HOUNGBEDJI", "afiavi rose", Naissance, telephone));
    }

    [Fact]
    public void Un_autre_telephone_de_tuteur_donne_une_autre_empreinte()
    {
        EmpreinteDedoublonnage.Calculer("Houngbédji", "Afiavi", Naissance, TuteurBuilder.Telephone("0197000001"))
            .ShouldNotBe(EmpreinteDedoublonnage.Calculer("Houngbédji", "Afiavi", Naissance, TuteurBuilder.Telephone("0197000002")));
    }

    [Fact]
    public void Une_identite_qui_porte_la_meme_empreinte_est_candidate()
    {
        var empreinte = EmpreinteDedoublonnage.Calculer("Houngbédji", "Afiavi", Naissance, TuteurBuilder.Telephone("0197000001"));
        var connue = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), empreinte, Temps.Au(2026, 9, 1));
        var autre = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), null, Temps.Au(2026, 9, 1));

        DetecteurDoublon.Candidats(empreinte, [connue, autre]).ShouldHaveSingleItem().ShouldBe(connue);
    }
}
