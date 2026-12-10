using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;
using Reporting.Application;
using Reporting.Application.Abstractions;
using Reporting.Application.Exports.Commands.PlanifierExport;
using Reporting.Application.Exports.Queries.TelechargerExport;
using Reporting.Application.Tableaux.Queries.ComparerEcoles;
using Reporting.Application.Tableaux.Queries.StatistiquesMinistere;
using Reporting.Application.Tableaux.Queries.TableauDeBordFondateur;

namespace Reporting.Tests.Application;

public sealed class IndicateursTests : IDisposable
{
    private static readonly Guid Ecole = Guid.CreateVersion7();
    private static readonly Guid Soeur = Guid.CreateVersion7();
    private static readonly DateTimeOffset Maintenant = new(2026, 10, 15, 8, 0, 0, TimeSpan.Zero);

    private readonly ApplicationDeTest _app = new(
        s => s.AddReportingApplication(),
        s =>
        {
            s.AddSingleton<IProjectionStore, ProjectionsEnMemoire>();
            s.AddSingleton<IGenerateurExcel, ExcelDeTest>();
            s.AddSingleton<IGenerateurPdf, GenerateurPdfDeTest>();
            s.AddSingleton<StockageEnMemoire>();
            s.AddSingleton<IStockageFichiers>(sp => sp.GetRequiredService<StockageEnMemoire>());
            s.AddSingleton<IAnnuaireGroupes, GroupeDeTest>();
        },
        Maintenant);

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Les_evenements_alimentent_le_tableau_de_bord_et_la_comparaison_du_groupe()
    {
        var eleve = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        await Recevoir(new Scolarite.Contracts.V1.EleveInscrit(eleve, Guid.CreateVersion7(), classe, Guid.CreateVersion7(), false, Maintenant), Ecole);
        await Recevoir(new Finance.Contracts.V1.EcheancierCree(Guid.CreateVersion7(), eleve, Guid.CreateVersion7(), 175_000, "XOF", 4, Maintenant), Ecole);
        await Recevoir(new Finance.Contracts.V1.PaiementRecu(Guid.CreateVersion7(), Guid.CreateVersion7(), eleve, 70_000, "XOF", "Especes", null, null, "REC-C1-2026-000001", Maintenant), Ecole);
        await Recevoir(new Finance.Contracts.V1.EcheanceEnRetard(Guid.CreateVersion7(), Guid.CreateVersion7(), eleve, 50_000, "XOF", new DateOnly(2026, 10, 1), Maintenant), Ecole);
        await Recevoir(new Finance.Contracts.V1.PaiementRecu(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), 30_000, "XOF", "Especes", null, null, "REC-C1-2026-000002", Maintenant), Soeur);

        _app.Utilisateur.Devient(Ecole, Roles.Fondateur);
        var tableau = (await _app.Envoyer(new TableauDeBordFondateurQuery())).Value;
        (tableau.Encaisse, tableau.Attendu, tableau.Effectif, tableau.Impayes).ShouldBe((70_000, 175_000, 1, 105_000));

        var groupe = (await _app.Envoyer(new ComparerEcolesQuery())).Value;
        groupe.Encaisse.ShouldBe(100_000);
        groupe.Ecoles.Count.ShouldBe(2);

        var export = (await _app.Envoyer(new PlanifierExportCommand(TypeExport.Impayes))).Value;
        (await _app.Envoyer(new TelechargerExportQuery(export))).Value.Contenu.ShouldBe([1]);

        var consolide = (await _app.Envoyer(new TableauDeBordFondateurQuery([Ecole, Soeur]))).Value;
        consolide.Encaisse.ShouldBe(100_000);
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new TableauDeBordFondateurQuery([Ecole, Soeur]))).Error.ShouldBe(ReportingErrors.EcoleHorsGroupe);
    }

    [Fact]
    public async Task Le_taux_d_absenteisme_du_ministere_ne_compte_pas_les_absences_justifiees()
    {
        var classe = Guid.CreateVersion7();
        var jour = new DateOnly(2026, 10, 5);
        await Recevoir(new VieScolaire.Contracts.V1.AppelValide(Guid.CreateVersion7(), classe, jour, 36, 4, 0), Ecole);
        await Recevoir(new VieScolaire.Contracts.V1.AbsenceJustifiee(Guid.CreateVersion7(), Guid.CreateVersion7(), Maintenant, classe, jour), Ecole);
        await Recevoir(new VieScolaire.Contracts.V1.AbsenceJustifiee(Guid.CreateVersion7(), Guid.CreateVersion7(), Maintenant), Ecole);

        _app.Utilisateur.Devient(Ecole, Roles.Directeur);

        // 3 absences non justifiées sur 40 élèves appelés ; l'ancien message sans classe ni date est ignoré.
        (await _app.Envoyer(new StatistiquesMinistereQuery())).Value.TauxAbsenteisme.ShouldBe(7.5m);
    }

    [Fact]
    public async Task Le_tableau_consolide_refuse_plus_de_50_ecoles()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Fondateur);

        await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(new TableauDeBordFondateurQuery([.. Enumerable.Range(0, 51).Select(_ => Guid.CreateVersion7())])));
    }

    private async Task Recevoir<T>(T evenement, Guid ecole)
    {
        _app.Utilisateur.DevientSysteme(ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
    }

    private sealed class GroupeDeTest : IAnnuaireGroupes
    {
        public Task<IReadOnlyList<EcoleId>> EcolesDuGroupeAsync(EcoleId ecole, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<EcoleId>>([new EcoleId(Ecole), new EcoleId(Soeur)]);
    }
}
