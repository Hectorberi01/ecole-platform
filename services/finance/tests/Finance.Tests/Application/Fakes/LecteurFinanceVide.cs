using Finance.Application.Abstractions;
using Finance.Application.Caisse.Queries.JournalDeCaisse;
using Finance.Application.Encaissement.Queries.VerifierRecu;
using Finance.Application.Facturation.Queries.ImpayesParClasse;
using Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

namespace Finance.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurFinanceVide : ILecteurFinance
{
    public Task<SoldeEleveDto?> SoldeEleveAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult<SoldeEleveDto?>(null);

    public Task<JournalCaisseDto?> JournalDeCaisseAsync(Guid session, CancellationToken cancellationToken) => Task.FromResult<JournalCaisseDto?>(null);

    public Task<IReadOnlyList<ImpayeDto>> ImpayesAsync(Guid? classe, DateOnly aujourdhui, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ImpayeDto>>([]);

    public Task<RecuVerifieDto?> RecuAsync(string jeton, CancellationToken cancellationToken) => Task.FromResult<RecuVerifieDto?>(null);
}
