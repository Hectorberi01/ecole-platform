using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Notifications;

/// <summary>Valeurs des variables d'un modèle (eleve, date, montant...) ; clés en minuscules.</summary>
public sealed class VariablesMessage : ValueObject
{
    public const int LongueurMaximaleValeur = 200;

    private VariablesMessage(IReadOnlyDictionary<string, string> valeurs) => Valeurs = valeurs;

    public static VariablesMessage Aucune { get; } = new(new Dictionary<string, string>(StringComparer.Ordinal));

    public IReadOnlyDictionary<string, string> Valeurs { get; }

    public static Result<VariablesMessage> Depuis(IEnumerable<KeyValuePair<string, string>> valeurs)
    {
        ArgumentNullException.ThrowIfNull(valeurs);
        var dictionnaire = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (cle, valeur) in valeurs)
        {
            var cleValide = !string.IsNullOrEmpty(cle) && char.IsAsciiLetterLower(cle[0]) && cle.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_');
            if (!cleValide || valeur is null || valeur.Length > LongueurMaximaleValeur || !dictionnaire.TryAdd(cle, valeur))
            {
                return NotificationsErrors.VariablesInvalides;
            }
        }

        return new VariablesMessage(dictionnaire);
    }

    protected override IEnumerable<object?> GetEqualityComponents() =>
        Valeurs.OrderBy(v => v.Key, StringComparer.Ordinal).Select(v => (object?)$"{v.Key}={v.Value}");
}
