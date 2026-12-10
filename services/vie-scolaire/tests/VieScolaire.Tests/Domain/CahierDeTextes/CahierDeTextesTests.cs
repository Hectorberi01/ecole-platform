using VieScolaire.Domain.CahierDeTextes;
using VieScolaire.Tests.Domain.Builders;

namespace VieScolaire.Tests.Domain.CahierDeTextes;

public sealed class CahierDeTextesTests
{
    private static EntreeCahierDeTextes Entree() =>
        EntreeCahierDeTextes.Remplir(Ecoles.LesEtoiles, SeanceBuilder.SixiemeA, "maths", new DateOnly(2026, 10, 5), null, SeanceBuilder.Enseignant, "Fractions : addition et soustraction").Value;

    [Fact]
    public void Donner_un_devoir_leve_DevoirDonne()
    {
        var entree = Entree();

        entree.DonnerDevoir(SeanceBuilder.Enseignant, "Exercices 3 à 7 page 42", new DateOnly(2026, 10, 7), Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        var evenement = entree.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<DevoirDonne>();
        evenement.Matiere.ShouldBe("MATHS");
        evenement.DateRemise.ShouldBe(new DateOnly(2026, 10, 7));
    }

    [Fact]
    public void Un_devoir_se_rend_apres_la_seance()
    {
        Entree().DonnerDevoir(SeanceBuilder.Enseignant, "Exercices", new DateOnly(2026, 10, 5), Horloge.Au(2026, 10, 5)).Error.ShouldBe(CahierDeTextesErrors.DateRemiseInvalide);
    }

    [Fact]
    public void Seul_l_auteur_corrige_le_cahier()
    {
        Entree().Corriger(Guid.CreateVersion7(), "Autre contenu").Error.ShouldBe(CahierDeTextesErrors.PasLAuteur);
    }
}
