using VieScolaire.Domain.Discipline;
using VieScolaire.Tests.Domain.Builders;

namespace VieScolaire.Tests.Domain.Discipline;

public sealed class SanctionProposeeTests
{
    private static readonly Guid Surveillant = Guid.CreateVersion7();
    private static readonly Guid Directeur = Guid.CreateVersion7();

    private static Sanction Proposee() =>
        Sanction.Proposer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, null, TypeSanction.Retenue, DureeSanction.Depuis(2).Value, new DateOnly(2026, 10, 7), Surveillant).Value;

    [Fact]
    public void Une_sanction_proposee_n_est_annoncee_qu_a_sa_validation()
    {
        var sanction = Proposee();
        sanction.Statut.ShouldBe(StatutSanction.Proposee);
        sanction.DomainEvents.ShouldBeEmpty();

        sanction.Valider(Directeur, Horloge.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();

        sanction.Statut.ShouldBe(StatutSanction.Prononcee);
        sanction.PrononceePar.ShouldBe(Directeur);
        sanction.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<SanctionPrononcee>();
        sanction.Valider(Directeur, Horloge.Au(2026, 10, 6)).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public void Une_proposition_refusee_est_annulee_avec_motif()
    {
        var sanction = Proposee();

        sanction.Annuler("Fait non établi").IsSuccess.ShouldBeTrue();

        sanction.Statut.ShouldBe(StatutSanction.Annulee);
    }

    [Fact]
    public void Une_exclusion_proposee_sans_incident_grave_est_refusee()
    {
        Sanction.Proposer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, null, TypeSanction.ExclusionDefinitive, null, new DateOnly(2026, 10, 7), Surveillant)
            .Error.ShouldBe(DisciplineErrors.ExclusionSansIncidentGrave);
    }
}
