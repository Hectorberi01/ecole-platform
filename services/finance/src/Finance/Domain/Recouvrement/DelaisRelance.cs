namespace Finance.Domain.Recouvrement;

/// <summary>Jours depuis l'ouverture du dossier avant chaque palier.</summary>
public sealed record DelaisRelance(int Relance, int Appel, int MiseEnDemeure)
{
    public static readonly DelaisRelance Defaut = new(7, 15, 30);

    public int Pour(PalierRelance palier) => palier switch
    {
        PalierRelance.Relance => Relance,
        PalierRelance.Appel => Appel,
        PalierRelance.MiseEnDemeure => MiseEnDemeure,
        _ => 0,
    };
}
