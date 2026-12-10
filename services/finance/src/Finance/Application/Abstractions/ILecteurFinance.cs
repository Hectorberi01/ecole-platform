using Finance.Application.Caisse.Queries.JournalDeCaisse;
using Finance.Application.Encaissement.Queries.VerifierRecu;
using Finance.Application.Facturation.Queries.ImpayesParClasse;
using Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

namespace Finance.Application.Abstractions;

/// <summary>Modèles de lecture (SQL, sans agrégat).</summary>
public interface ILecteurFinance
{
    Task<SoldeEleveDto?> SoldeEleveAsync(Guid eleve, CancellationToken cancellationToken);

    Task<JournalCaisseDto?> JournalDeCaisseAsync(Guid session, CancellationToken cancellationToken);

    Task<IReadOnlyList<ImpayeDto>> ImpayesAsync(Guid? classe, DateOnly aujourdhui, CancellationToken cancellationToken);

    /// <summary>Toutes écoles : le reçu se vérifie par le jeton de son QR.</summary>
    Task<RecuVerifieDto?> RecuAsync(string jeton, CancellationToken cancellationToken);
}
