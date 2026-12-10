using BuildingBlocks.Domain;
using Finance.Domain.Tarification;

namespace Finance.Tests.Domain.Builders;

/// <summary>Grille de 6e : inscription 25 000, scolarité 150 000 en 3 tranches, cantine facultative 45 000 en 3 tranches.</summary>
public static class GrilleBuilder
{
    public static readonly Guid Annee = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000a1");

    public static readonly DateOnly[] DatesTranches = [new(2026, 9, 30), new(2027, 1, 15), new(2027, 4, 15)];

    public static GrilleTarifaire Sixieme(bool avecReductions = true)
    {
        var grille = GrilleTarifaire.Creer(Ecoles.LesEtoiles, Annee, "Sixieme").Value;
        grille.AjouterFrais(TypeFrais.Inscription, "Frais d'inscription", Money.FromXof(25_000), 1).IsSuccess.ShouldBeTrue();
        grille.AjouterFrais(TypeFrais.Scolarite, "Scolarité", Money.FromXof(150_000), 3).IsSuccess.ShouldBeTrue();
        grille.AjouterFrais(TypeFrais.Cantine, "Cantine", Money.FromXof(45_000), 3, obligatoire: false).IsSuccess.ShouldBeTrue();
        if (avecReductions)
        {
            grille.AjouterReduction(TypeReduction.Fratrie, Pourcentage.Depuis(10).Value, [TypeFrais.Scolarite], rangMinimal: 2).IsSuccess.ShouldBeTrue();
            grille.AjouterReduction(TypeReduction.EnfantDuPersonnel, Pourcentage.Depuis(50).Value, [TypeFrais.Scolarite, TypeFrais.Cantine]).IsSuccess.ShouldBeTrue();
        }

        return grille;
    }

    public static SituationEleve Aine => new(1, false, false, []);
}
