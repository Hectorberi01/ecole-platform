using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;
using Scolarite.Tests.Application.Fakes;

namespace Scolarite.Tests.Application;

public sealed class AnneesScolairesTests : IDisposable
{
    private static readonly EcoleId Ecole = new(Guid.CreateVersion7());

    private readonly ApplicationDeTest _app = ScolariteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task L_annee_ouverte_est_listee_avec_ses_trimestres()
    {
        await _app.Rentree(Ecole);
        _app.Utilisateur.Devient(Ecole.Value, Roles.Enseignant);

        var annees = (await _app.Envoyer(new ListerAnneesScolairesQuery())).Value;

        var annee = annees.ShouldHaveSingleItem();
        annee.Libelle.ShouldBe("2026-2027");
        annee.Statut.ShouldBe("Ouverte");
        annee.Periodes.Select(p => (p.Numero, p.Debut)).ShouldBe([(1, new DateOnly(2026, 9, 1)), (2, new DateOnly(2027, 1, 4)), (3, new DateOnly(2027, 4, 6))]);
    }

    [Fact]
    public async Task Un_parent_lit_les_annees_pour_les_bulletins_de_ses_enfants()
    {
        _app.Utilisateur.Devient(Ecole.Value, Roles.Parent);

        (await _app.Envoyer(new ListerAnneesScolairesQuery())).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Un_intrus_sans_role_ne_liste_pas_les_annees()
    {
        _app.Utilisateur.Devient(Ecole.Value);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new ListerAnneesScolairesQuery()));
    }
}
