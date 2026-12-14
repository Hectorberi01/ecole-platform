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

namespace Finance.Application.Abstractions;

/// <summary>Modèles de lecture (SQL, sans agrégat).</summary>
public interface ILecteurFinance
{
    Task<SoldeEleveDto?> SoldeEleveAsync(Guid eleve, CancellationToken cancellationToken);

    Task<JournalCaisseDto?> JournalDeCaisseAsync(Guid session, CancellationToken cancellationToken);

    Task<IReadOnlyList<ImpayeDto>> ImpayesAsync(Guid? classe, DateOnly aujourdhui, CancellationToken cancellationToken);

    /// <summary>Toutes écoles : le reçu se vérifie par le jeton de son QR.</summary>
    Task<RecuVerifieDto?> RecuAsync(string jeton, CancellationToken cancellationToken);

    Task<IReadOnlyList<GrilleDto>> GrillesAsync(Guid? annee, CancellationToken cancellationToken);

    Task<IReadOnlyList<EcheanceEleveDto>> EcheancesAsync(CancellationToken cancellationToken);

    /// <summary>Reçus depuis la date (tous si nulle), de tous les élèves ou d'un seul.</summary>
    Task<IReadOnlyList<RecuDto>> RecusAsync(DateOnly? depuis, Guid? eleve, CancellationToken cancellationToken);

    Task<SessionCaisseDto?> SessionOuverteAsync(Guid caissier, CancellationToken cancellationToken);

    Task<IReadOnlyList<DepenseDto>> DepensesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<RelanceDto>> RelancesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ActionRelanceDto>> HistoriqueRelancesAsync(Guid eleve, CancellationToken cancellationToken);
}
