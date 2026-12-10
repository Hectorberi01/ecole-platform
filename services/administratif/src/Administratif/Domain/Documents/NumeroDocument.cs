using System.Globalization;
using BuildingBlocks.Domain;

namespace Administratif.Domain.Documents;

/// <summary>Numéro continu par type et par année : CS-2026-00012 (certificat de scolarité), CR-... (radiation)...</summary>
public sealed class NumeroDocument : ValueObject
{
    private NumeroDocument(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static NumeroDocument Generer(TypeDocument type, int annee, int sequence)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequence);
        var prefixe = type switch
        {
            TypeDocument.CertificatScolarite => "CS",
            TypeDocument.AttestationFrequentation => "AF",
            TypeDocument.AttestationReussite => "AR",
            TypeDocument.CertificatRadiation => "CR",
            TypeDocument.DossierTransfert => "DT",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Type de document inconnu."),
        };
        return new NumeroDocument(string.Create(CultureInfo.InvariantCulture, $"{prefixe}-{annee}-{sequence:D5}"));
    }

    public static NumeroDocument FromValue(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);
        return new NumeroDocument(valeur);
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
