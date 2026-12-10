using Evaluation.Domain.BulletinsExternes;
using Evaluation.Tests.Domain.Builders;

namespace Evaluation.Tests.Domain.BulletinsExternes;

public sealed class BulletinRecuTests
{
    [Fact]
    public void Un_bulletin_recu_par_transfert_est_enregistre_en_lecture_seule()
    {
        var origine = EcoleOrigine.Depuis(Guid.CreateVersion7(), "CS La Lumière").Value;

        var bulletin = BulletinRecu.Enregistrer(
            Ecoles.LesEtoiles, EvaluationBuilder.Afiavi, origine, "Trimestre 1 2026-2027", [("Mathématiques", 4, 14m)], 13.5m, null, true, Horloge.Au(2027, 1, 10)).Value;

        bulletin.Lignes.ShouldHaveSingleItem().Moyenne.ShouldBe(14m);
        bulletin.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<BulletinRecuEnregistre>().PrisEnCompte.ShouldBeTrue();
    }

    [Fact]
    public void Un_bulletin_hors_plateforme_exige_son_scan()
    {
        var origine = EcoleOrigine.Depuis(null, "École publique de Godomey").Value;

        BulletinRecu.Enregistrer(Ecoles.LesEtoiles, EvaluationBuilder.Afiavi, origine, "Trimestre 1", [("Français", null, 11m)], 11m, null, false, Horloge.Au(2027, 1, 10)).Error
            .ShouldBe(BulletinsExternesErrors.SansSource);
    }

    [Fact]
    public void Une_moyenne_au_dessus_de_20_est_refusee()
    {
        var origine = EcoleOrigine.Depuis(Guid.CreateVersion7(), "CS La Lumière").Value;

        BulletinRecu.Enregistrer(Ecoles.LesEtoiles, EvaluationBuilder.Afiavi, origine, "Trimestre 1", [("Maths", 4, 21m)], null, null, true, Horloge.Au(2027, 1, 10)).Error
            .ShouldBe(BulletinsExternesErrors.LigneInvalide);
    }
}
