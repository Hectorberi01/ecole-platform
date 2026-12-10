using BuildingBlocks.Domain;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Comptes;

public sealed class EnfantsSuivisTests
{
    private static readonly EcoleId Ecole = EcoleId.Nouveau();

    [Fact]
    public void Rattacher_un_enfant_donne_le_role_parent_dans_l_ecole_une_seule_fois()
    {
        var parent = UtilisateurBuilder.Parent();

        parent.RattacherEnfant(Ecole, Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        parent.RattacherEnfant(Ecole, Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        parent.Enfants.Count.ShouldBe(2);
        parent.RolesDansLEcole(Ecole).ShouldHaveSingleItem().Role.ShouldBe(Role.Parent);
        parent.DomainEvents.OfType<RoleAttribue>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Le_role_parent_passe_en_lecture_seule_quand_le_dernier_enfant_quitte_l_ecole()
    {
        var parent = UtilisateurBuilder.Parent();
        var aine = Guid.CreateVersion7();
        var cadet = Guid.CreateVersion7();
        parent.RattacherEnfant(Ecole, aine, Temps.Au(2026, 9, 2));
        parent.RattacherEnfant(Ecole, cadet, Temps.Au(2026, 9, 2));

        parent.DetacherEnfant(Ecole, aine).IsSuccess.ShouldBeTrue();
        parent.RolesDansLEcole(Ecole).Single().Etat.ShouldBe(EtatAttribution.Active);

        parent.DetacherEnfant(Ecole, cadet).IsSuccess.ShouldBeTrue();
        parent.RolesDansLEcole(Ecole).Single().Etat.ShouldBe(EtatAttribution.LectureSeule);
    }

    [Fact]
    public void Un_nouvel_enfant_dans_l_ecole_reactive_le_role_parent()
    {
        var parent = UtilisateurBuilder.Parent();
        var enfant = Guid.CreateVersion7();
        parent.RattacherEnfant(Ecole, enfant, Temps.Au(2026, 9, 2));
        parent.DetacherEnfant(Ecole, enfant);

        parent.RattacherEnfant(Ecole, Guid.CreateVersion7(), Temps.Au(2027, 9, 2));

        parent.RolesDansLEcole(Ecole).Single().Etat.ShouldBe(EtatAttribution.Active);
    }

    [Fact]
    public void Detacher_un_enfant_non_suivi_est_refuse()
    {
        UtilisateurBuilder.Parent().DetacherEnfant(Ecole, Guid.CreateVersion7()).Error.ShouldBe(ComptesErrors.EnfantNonSuivi);
    }

    [Fact]
    public void Un_utilisateur_bloque_ne_recoit_pas_d_enfant()
    {
        var parent = UtilisateurBuilder.Parent();
        parent.Bloquer("Fraude", Temps.Au(2026, 9, 2));

        parent.RattacherEnfant(Ecole, Guid.CreateVersion7(), Temps.Au(2026, 9, 3)).Error.ShouldBe(AutorisationsErrors.UtilisateurBloque);
    }
}
