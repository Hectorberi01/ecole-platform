using Finance.Application.Abstractions;
using Finance.Application.Caisse.Queries.JournalDeCaisse;
using Finance.Application.Caisse.Queries.SessionCourante;
using Finance.Application.Depenses.Queries.ListerDepenses;
using Finance.Application.Encaissement.Queries.ListerRecus;
using Finance.Application.Encaissement.Queries.VerifierRecu;
using Finance.Application.Facturation.Queries.ImpayesParClasse;
using Finance.Application.Facturation.Queries.ListerEcheances;
using Finance.Application.Facturation.Queries.ObtenirSoldeEleve;
using Finance.Application.Recouvrement.Queries.HistoriqueRelances;
using Finance.Application.Recouvrement.Queries.ListerRelances;
using Finance.Application.Tarification.Queries.ListerGrilles;

namespace Finance.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurFinanceVide : ILecteurFinance
{
    public Task<SoldeEleveDto?> SoldeEleveAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult<SoldeEleveDto?>(null);

    public Task<JournalCaisseDto?> JournalDeCaisseAsync(Guid session, CancellationToken cancellationToken) => Task.FromResult<JournalCaisseDto?>(null);

    public Task<IReadOnlyList<ImpayeDto>> ImpayesAsync(Guid? classe, DateOnly aujourdhui, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ImpayeDto>>([]);

    public Task<RecuVerifieDto?> RecuAsync(string jeton, CancellationToken cancellationToken) => Task.FromResult<RecuVerifieDto?>(null);

    public Task<IReadOnlyList<GrilleDto>> GrillesAsync(Guid? annee, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<GrilleDto>>([]);

    public Task<IReadOnlyList<EcheanceEleveDto>> EcheancesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EcheanceEleveDto>>([]);

    public Task<IReadOnlyList<RecuDto>> RecusAsync(DateOnly? depuis, Guid? eleve, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<RecuDto>>([]);

    public Task<SessionCaisseDto?> SessionOuverteAsync(Guid caissier, CancellationToken cancellationToken) => Task.FromResult<SessionCaisseDto?>(null);

    public Task<IReadOnlyList<DepenseDto>> DepensesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<DepenseDto>>([]);

    public Task<IReadOnlyList<RelanceDto>> RelancesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<RelanceDto>>([]);

    public Task<IReadOnlyList<ActionRelanceDto>> HistoriqueRelancesAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ActionRelanceDto>>([]);
}
