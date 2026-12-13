using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Plateforme.Application.EcolesClientes.Commands.CreerEcoleCliente;
using Plateforme.Application.EcolesClientes.Commands.DemarrerEssai;
using Plateforme.Tests.Application.Fakes;
using V1 = Plateforme.Contracts.V1;

namespace Plateforme.Tests.Application;

public sealed class GroupeScolaireTests : IDisposable
{
    private readonly ApplicationDeTest _app = PlateformeDeTest.Creer();

    public GroupeScolaireTests() => _app.Utilisateur.Devient(null, Roles.AdminPlateforme);

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Le_groupe_scolaire_est_transmis_au_provisionnement()
    {
        var groupe = Guid.CreateVersion7();
        var ecole = (await _app.Envoyer(new CreerEcoleClienteCommand("CS Les Lauriers Calavi", "Abomey-Calavi", "BJ", "Jean Houénou", "Fondateur", "+229 01 21 36 45 80", groupe))).Value;

        (await _app.Envoyer(new DemarrerEssaiCommand(ecole))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.EcoleProvisionnee>().ShouldHaveSingleItem().GroupeScolaireId.ShouldBe(groupe);
    }
}
