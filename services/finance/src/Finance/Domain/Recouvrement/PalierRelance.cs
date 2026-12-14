namespace Finance.Domain.Recouvrement;

/// <summary>Paliers successifs d'un impayé : SMS au retard, SMS de relance, appel, mise en demeure.</summary>
public enum PalierRelance
{
    Rappel = 1,
    Relance = 2,
    Appel = 3,
    MiseEnDemeure = 4,
}
