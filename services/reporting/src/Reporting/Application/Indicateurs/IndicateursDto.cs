using Reporting.Domain.Indicateurs;

namespace Reporting.Application.Indicateurs;

/// <summary>Montants en XOF ; taux en pourcentage.</summary>
public sealed record IndicateursDto(
    Guid EcoleId, long Encaisse, long Attendu, decimal TauxRecouvrement, long Impayes, int Effectif,
    long MasseSalariale, decimal RatioMasseSalarialeRecettes, decimal TauxAbsenteisme, decimal TauxReussite)
{
    public static IndicateursDto Depuis(IndicateursEcole i)
    {
        ArgumentNullException.ThrowIfNull(i);
        return new(i.Ecole, i.Encaisse.Amount, i.Attendu.Amount, i.TauxRecouvrement, i.Impayes.Amount, i.Effectif,
            i.MasseSalariale.Amount, i.RatioMasseSalarialeRecettes, i.TauxAbsenteisme, i.TauxReussite);
    }
}
