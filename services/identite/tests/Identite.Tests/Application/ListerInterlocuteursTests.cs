using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Application.Comptes.Queries.ListerInterlocuteurs;
using Identite.Domain.Autorisations;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Application;

public sealed class ListerInterlocuteursTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_parent_voit_la_direction_puis_les_enseignants_sans_les_autres_parents()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        var enseignant = _app.AjouterPersonnel("brice@lesetoiles.bj");
        enseignant.AttribuerRole(Role.Enseignant, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        var directrice = _app.AjouterPersonnel("awa@lesetoiles.bj");
        directrice.AttribuerRole(Role.Directeur, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        directrice.AttribuerRole(Role.Enseignant, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge);
        _app.AjouterParent().RattacherEnfant(Ecoles.LesEtoiles, Guid.CreateVersion7(), _app.Horloge);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Parent);

        var liste = (await _app.Envoyer(new ListerInterlocuteursQuery())).Value;

        liste.Select(i => (i.Id, i.Role)).ShouldBe([(directrice.Id.Value, Roles.Directeur), (enseignant.Id.Value, Roles.Enseignant)]);
    }

    [Fact]
    public async Task Le_personnel_n_utilise_pas_cette_liste()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Enseignant);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new ListerInterlocuteursQuery()));
    }
}
