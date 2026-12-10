using Rh.Domain.Personnel;
using Rh.Tests.Domain.Builders;

namespace Rh.Tests.Domain.Personnel;

public sealed class EmployeTests
{
    [Fact]
    public void Embaucher_leve_PersonnelEmbauche_avec_le_poste()
    {
        var employe = Employe.Embaucher(Ecoles.LesEtoiles, "dossou", "Rodrigue", null, TypePoste.Enseignant, new DateOnly(2026, 9, 1), Horloge.Au(2026, 9, 1)).Value;

        employe.Nom.ShouldBe("DOSSOU");
        employe.Occupe(TypePoste.Enseignant).ShouldBeTrue();
        employe.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PersonnelEmbauche>().TypePoste.ShouldBe(TypePoste.Enseignant);
    }

    [Fact]
    public void Embaucher_sans_nom_echoue()
    {
        Employe.Embaucher(Ecoles.LesEtoiles, " ", "Rodrigue", null, TypePoste.Enseignant, new DateOnly(2026, 9, 1), Horloge.Au(2026, 9, 1)).Error
            .ShouldBe(PersonnelErrors.IdentiteObligatoire);
    }

    [Fact]
    public void Un_enseignant_peut_aussi_etre_surveillant_mais_pas_deux_fois_enseignant()
    {
        var employe = EmployeBuilder.Enseignant();

        employe.AjouterPoste(TypePoste.Surveillance, new DateOnly(2026, 10, 1)).IsSuccess.ShouldBeTrue();
        employe.AjouterPoste(TypePoste.Enseignant, new DateOnly(2026, 10, 1)).Error.ShouldBe(PersonnelErrors.PosteDejaOccupe);
    }

    [Fact]
    public void Le_dernier_poste_ne_se_termine_pas_sans_sortie()
    {
        var employe = EmployeBuilder.Enseignant();

        employe.TerminerPoste(employe.Postes.Single().Id, new DateOnly(2027, 1, 1)).Error.ShouldBe(PersonnelErrors.DernierPoste);
    }

    [Fact]
    public void Sortir_termine_tous_les_postes_et_leve_PersonnelSorti()
    {
        var employe = EmployeBuilder.Enseignant();
        employe.AjouterPoste(TypePoste.Surveillance, new DateOnly(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        employe.Sortir(new DateOnly(2027, 7, 31), Horloge.Au(2027, 7, 31)).IsSuccess.ShouldBeTrue();

        employe.Postes.ShouldAllBe(p => !p.EstEnCours);
        employe.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PersonnelSorti>();
        employe.AjouterPoste(TypePoste.Direction, new DateOnly(2027, 8, 1)).Error.ShouldBe(PersonnelErrors.EmployeSorti);
    }

    [Fact]
    public void Sortir_avant_l_embauche_echoue()
    {
        EmployeBuilder.Enseignant().Sortir(new DateOnly(2026, 8, 1), Horloge.Au(2026, 9, 2)).Error.ShouldBe(PersonnelErrors.DateIncoherente);
    }
}
