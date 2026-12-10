namespace Plateforme.Domain.FacturationSaas;

/// <summary>Écarts corrigés (ajoutés, retirés) et élèves comptés absents de l'instantané.</summary>
public sealed record Rapprochement(int Ajoutes, int Retires, int Inexpliques)
{
    public bool SansEcart => Ajoutes == 0 && Retires == 0 && Inexpliques == 0;
}
