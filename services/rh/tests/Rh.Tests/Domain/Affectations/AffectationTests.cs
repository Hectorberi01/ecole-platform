using Rh.Domain.Affectations;
using Rh.Domain.Personnel;
using Rh.Tests.Domain.Builders;

namespace Rh.Tests.Domain.Affectations;

public sealed class AffectationTests
{
    private static readonly Guid SixiemeA = Guid.CreateVersion7();
    private static readonly Guid Annee = Guid.CreateVersion7();

    [Fact]
    public void Affecter_un_enseignant_leve_EnseignantAffecte_avec_son_compte()
    {
        var enseignant = EmployeBuilder.Enseignant();

        var affectation = Affectation.Affecter(enseignant, SixiemeA, " maths ", Annee, [], Horloge.Au(2026, 9, 1)).Value;

        affectation.Matiere.ShouldBe("MATHS");
        affectation.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EnseignantAffecte>().Utilisateur.ShouldBe(enseignant.Utilisateur);
    }

    [Fact]
    public void Un_secretaire_n_est_pas_affecte_a_une_classe()
    {
        Affectation.Affecter(EmployeBuilder.Enseignant(TypePoste.Secretariat), SixiemeA, "MATHS", Annee, [], Horloge.Au(2026, 9, 1)).Error
            .ShouldBe(AffectationsErrors.PasEnseignant);
    }

    [Fact]
    public void Deux_enseignants_sur_la_meme_matiere_de_la_meme_classe_sont_refuses()
    {
        var premiere = Affectation.Affecter(EmployeBuilder.Enseignant(), SixiemeA, "MATHS", Annee, [], Horloge.Au(2026, 9, 1)).Value;

        Affectation.Affecter(EmployeBuilder.Enseignant(), SixiemeA, "maths", Annee, [premiere], Horloge.Au(2026, 9, 1)).Error
            .ShouldBe(AffectationsErrors.MatiereDejaPourvue);
    }

    [Fact]
    public void Apres_un_retrait_un_autre_enseignant_peut_etre_affecte()
    {
        var premiere = Affectation.Affecter(EmployeBuilder.Enseignant(), SixiemeA, "MATHS", Annee, [], Horloge.Au(2026, 9, 1)).Value;
        premiere.Retirer(Horloge.Au(2026, 11, 1)).IsSuccess.ShouldBeTrue();

        Affectation.Affecter(EmployeBuilder.Enseignant(), SixiemeA, "MATHS", Annee, [premiere], Horloge.Au(2026, 11, 2)).IsSuccess.ShouldBeTrue();
        premiere.DomainEvents.OfType<AffectationRetiree>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Un_code_matiere_avec_espace_est_refuse()
    {
        Affectation.Affecter(EmployeBuilder.Enseignant(), SixiemeA, "SVT PC", Annee, [], Horloge.Au(2026, 9, 1)).Error.ShouldBe(AffectationsErrors.MatiereInvalide);
    }
}
