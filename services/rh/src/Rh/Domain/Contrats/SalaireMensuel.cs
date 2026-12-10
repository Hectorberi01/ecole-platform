using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Contrats;

/// <summary>Salaire brut mensuel ; donnée sensible, chiffrée par l'infrastructure.</summary>
public sealed class SalaireMensuel : ValueObject
{
    private SalaireMensuel(Money montant) => Montant = montant;

    public Money Montant { get; }

    public static Result<SalaireMensuel> Depuis(Money montant) =>
        montant.Amount > 0 && montant.Currency == Money.Xof ? new SalaireMensuel(montant) : ContratsErrors.MontantInvalide;

    public override string ToString() => "***";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Montant;
    }
}
