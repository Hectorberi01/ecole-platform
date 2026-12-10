using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Encaissement;

public sealed class MotifAnnulation : ValueObject
{
    private MotifAnnulation(string texte) => Texte = texte;

    public string Texte { get; }

    public static Result<MotifAnnulation> Depuis(string texte)
    {
        var motif = (texte ?? string.Empty).Trim();
        return motif.Length is >= 5 and <= 200 ? new MotifAnnulation(motif) : EncaissementErrors.MotifInvalide;
    }

    public override string ToString() => Texte;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Texte;
    }
}
