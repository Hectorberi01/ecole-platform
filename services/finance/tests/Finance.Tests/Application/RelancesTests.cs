using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Finance.Application.Echanges;
using Finance.Application.Facturation.Commands.DetecterEcheancesEnRetard;
using Finance.Application.Recouvrement.Commands.EnvoyerSmsRelance;
using Finance.Application.Recouvrement.Commands.NoterAppel;
using Finance.Application.Recouvrement.Commands.SuivreRelances;
using Finance.Domain.Recouvrement;
using Finance.Tests.Application.Fakes;
using V1 = Finance.Contracts.V1;
using static Finance.Tests.Application.Fakes.FinanceDeTest;

namespace Finance.Tests.Application;

public sealed class RelancesTests : IDisposable
{
    private readonly ApplicationDeTest _app = Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Un_impaye_ouvre_un_dossier_qui_monte_jusqu_au_sms_de_relance()
    {
        await EcheancierEnRetard();

        (await Suivre()).ShouldBe(1);
        var dossier = _app.Service<DossiersRelanceEnMemoire>().Tous.ShouldHaveSingleItem();
        dossier.Palier.ShouldBe(PalierRelance.Rappel);

        _app.Horloge.Advance(TimeSpan.FromDays(7));
        await Suivre();

        dossier.Palier.ShouldBe(PalierRelance.Relance);
        var sms = _app.Publicateur.De<V1.RelanceImpayeEnvoyee>().ShouldHaveSingleItem();
        sms.Reste.ShouldBeGreaterThan(0);
        sms.Manuelle.ShouldBeFalse();
    }

    [Fact]
    public async Task La_secretaire_note_un_appel_et_ne_peut_pas_renvoyer_un_sms_le_jour_meme()
    {
        await EcheancierEnRetard();
        await Suivre();
        var dossier = _app.Service<DossiersRelanceEnMemoire>().Tous.Single().Id.Value;

        _app.Utilisateur.Devient(Ecole, Roles.Secretaire);
        (await _app.Envoyer(new NoterAppelCommand(dossier, ResultatAppelDto.PasDeReponse, "Messagerie", null))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new EnvoyerSmsRelanceCommand(dossier))).Error.ShouldBe(RecouvrementErrors.SmsTropRapproche);
    }

    [Fact]
    public async Task Un_enseignant_ne_voit_pas_les_relances()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new NoterAppelCommand(Guid.CreateVersion7(), ResultatAppelDto.Joint, null, null)));
    }

    private async Task EcheancierEnRetard()
    {
        await _app.PublierGrille();
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), "InscriptionDemandee", 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<Scolarite.Contracts.V1.InscriptionDemandee>>()
            .HandleAsync(new Scolarite.Contracts.V1.InscriptionDemandee(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), Annee, "Nouvelle", Maintenant), contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
        _app.Horloge.Advance(TimeSpan.FromDays(60));
        (await _app.Envoyer(new DetecterEcheancesEnRetardCommand())).Value.ShouldBeGreaterThan(0);
    }

    private async Task<int> Suivre()
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        return (await _app.Envoyer(new SuivreRelancesCommand())).Value;
    }
}
