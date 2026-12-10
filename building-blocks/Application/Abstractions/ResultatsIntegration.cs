using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.Application.Abstractions;

public static class ResultatsIntegration
{
    /// <summary>Lève EvenementRejeteException si la commande interne a échoué.</summary>
    public static void LeverSiEchec(this IResultBase resultat, string evenement)
    {
        ArgumentNullException.ThrowIfNull(resultat);
        if (!resultat.IsSuccess)
        {
            throw new EvenementRejeteException($"{evenement} rejeté : {resultat.Error.Code} ({resultat.Error.Message}).");
        }
    }
}
