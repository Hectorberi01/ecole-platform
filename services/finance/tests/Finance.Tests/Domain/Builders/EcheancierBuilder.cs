using Finance.Domain.Facturation;
using Finance.Domain.Tarification;

namespace Finance.Tests.Domain.Builders;

public static class EcheancierBuilder
{
    public static readonly Guid Eleve = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000e1");
    public static readonly Guid Inscription = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000f1");

    /// <summary>Inscription 25 000 au 30/09, scolarité 50 000 aux 30/09, 15/01 et 15/04 : 175 000 au total.</summary>
    public static Echeancier PourUnAine()
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), GrilleBuilder.Aine);
        var echeancier = Echeancier.Generer(Ecoles.LesEtoiles, Eleve, GrilleBuilder.Annee, Inscription, frais, GrilleBuilder.DatesTranches, Temps.Au(2026, 9, 1)).Value;
        echeancier.ClearDomainEvents();
        return echeancier;
    }
}
