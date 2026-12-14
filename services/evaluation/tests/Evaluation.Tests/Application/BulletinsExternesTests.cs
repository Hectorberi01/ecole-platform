using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Evaluation.Application.Bulletins.Commands.EnregistrerBulletinExterne;
using Evaluation.Application.Bulletins.Commands.RetirerBulletinExterne;
using Evaluation.Application.Bulletins.Queries.BulletinsExternes;
using Evaluation.Domain.BulletinsExternes;
using static Evaluation.Tests.Application.Fakes.EvaluationDeTest;

namespace Evaluation.Tests.Application;

public sealed class BulletinsExternesTests : IDisposable
{
    private static readonly Guid Afi = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Un_bulletin_papier_saisi_se_lit_puis_se_retire()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);

        var id = (await _app.Envoyer(Saisie("1er trimestre", rang: 6, effectif: 42))).Value;
        (await _app.Envoyer(Saisie("1er trimestre"))).Error.ShouldBe(BulletinsExternesErrors.DejaEnregistre);
        (await _app.Envoyer(Saisie("2e trimestre", rang: 50, effectif: 42))).Error.ShouldBe(BulletinsExternesErrors.RangInvalide);

        var lus = (await _app.Envoyer(new BulletinsExternesQuery(Afi))).Value;
        var lu = lus.ShouldHaveSingleItem();
        (lu.Ecole, lu.Annee, lu.Moyenne, lu.Rang, lu.Source, lu.Scan).ShouldBe(("Collège Les Cocotiers", "2025-2026", 12.45m, (int?)6, "saisie", true));
        (await _app.Envoyer(new ScanBulletinExterneQuery(Afi, id))).Value.TypeContenu.ShouldBe("image/png");

        (await _app.Envoyer(new RetirerBulletinExterneCommand(Afi, id))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new BulletinsExternesQuery(Afi))).Value.ShouldBeEmpty();
    }

    private static EnregistrerBulletinExterneCommand Saisie(string periode, int? rang = null, int? effectif = null) =>
        new(Afi, "Collège Les Cocotiers", "2025-2026", periode, "5e B", 12.45m, rang, effectif, "Bon trimestre.", new MemoryStream([1, 2, 3]), "bulletin.png");
}
