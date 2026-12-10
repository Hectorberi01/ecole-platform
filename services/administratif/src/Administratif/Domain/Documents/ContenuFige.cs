using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Documents;

/// <summary>Données imprimées sur le document au moment de la délivrance (nom, classe, année...), figées et scellées par une empreinte.</summary>
public sealed class ContenuFige : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private ContenuFige()
    {
    }
#pragma warning restore CS8618

    private ContenuFige(IReadOnlyDictionary<string, string> champs, string empreinte)
    {
        Champs = champs;
        Empreinte = empreinte;
    }

    public IReadOnlyDictionary<string, string> Champs { get; }

    /// <summary>SHA-256 des champs triés : prouve que le contenu n'a pas changé depuis la délivrance.</summary>
    public string Empreinte { get; }

    public static Result<ContenuFige> Depuis(IEnumerable<KeyValuePair<string, string>> champs)
    {
        ArgumentNullException.ThrowIfNull(champs);
        var copie = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var (cle, valeur) in champs)
        {
            if (string.IsNullOrWhiteSpace(cle) || string.IsNullOrWhiteSpace(valeur) || !copie.TryAdd(cle.Trim(), valeur.Trim()))
            {
                return DocumentsErrors.ContenuVide;
            }
        }

        if (copie.Count == 0)
        {
            return DocumentsErrors.ContenuVide;
        }

        var source = string.Join('\n', copie.Select(c => c.Key + "=" + c.Value));
        return new ContenuFige(copie.AsReadOnly(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source))));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Empreinte;
    }
}
