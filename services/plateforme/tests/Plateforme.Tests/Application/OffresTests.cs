using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Plateforme.Application.Abonnements.Commands.CreerOffre;
using Plateforme.Application.Abonnements.Queries.ListerOffres;
using Plateforme.Tests.Application.Fakes;

namespace Plateforme.Tests.Application;

public sealed class OffresTests : IDisposable
{
    private readonly ApplicationDeTest _app = PlateformeDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Une_offre_n_est_creee_qu_une_fois_par_nom_et_figure_au_catalogue()
    {
        _app.Utilisateur.Devient(null, Roles.AdminPlateforme);

        var premiere = await _app.Envoyer(new CreerOffreCommand("Établissement", 500, 2500));
        var seconde = await _app.Envoyer(new CreerOffreCommand("Établissement", 450, 100));
        var catalogue = await _app.Envoyer(new ListerOffresQuery());

        seconde.Value.ShouldBe(premiere.Value);
        catalogue.Value.ShouldHaveSingleItem().ShouldBe(new OffreDto(premiere.Value, "Établissement", 500, "XOF", 2500, true));
    }

    [Fact]
    public async Task Seul_l_administrateur_plateforme_cree_une_offre()
    {
        _app.Utilisateur.Devient(Guid.CreateVersion7(), Roles.Fondateur);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new CreerOffreCommand("Essentiel", 350, 100)));
    }
}
