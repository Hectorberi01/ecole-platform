using BuildingBlocks.Domain;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Comptes;

public sealed class CompteEleveTests
{
    private static readonly EcoleId Ecole = EcoleId.Nouveau();

    [Fact]
    public void Lier_sa_fiche_donne_le_role_eleve_limite_a_la_classe_une_seule_fois()
    {
        var eleve = UtilisateurBuilder.Parent();
        var fiche = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();

        eleve.LierEleve(Ecole, fiche, classe, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        eleve.LierEleve(Ecole, fiche, classe, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        eleve.Eleves.ShouldHaveSingleItem().ShouldBe(new EleveLie(Ecole, fiche));
        var role = eleve.RolesDansLEcole(Ecole).ShouldHaveSingleItem();
        role.Role.ShouldBe(Role.Eleve);
        role.Portee.ShouldBe(Portee.DeLaClasse(Ecole, classe));
    }

    [Fact]
    public void Le_compte_d_un_parent_ne_devient_pas_celui_de_son_enfant()
    {
        var parent = UtilisateurBuilder.Parent();
        var enfant = Guid.CreateVersion7();
        parent.RattacherEnfant(Ecole, enfant, Temps.Au(2026, 9, 2));

        parent.LierEleve(Ecole, enfant, Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).Error.ShouldBe(ComptesErrors.CompteNonEleve);
        parent.Eleves.ShouldBeEmpty();
    }

    [Fact]
    public void Un_compte_eleve_ne_porte_qu_une_fiche_par_ecole()
    {
        var eleve = UtilisateurBuilder.Parent();
        eleve.LierEleve(Ecole, Guid.CreateVersion7(), Guid.CreateVersion7(), Temps.Au(2026, 9, 2));

        eleve.LierEleve(Ecole, Guid.CreateVersion7(), Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).Error.ShouldBe(ComptesErrors.AutreEleveDansLEcole);
    }
}
