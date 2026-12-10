namespace Finance.Domain.Tarification;

/// <summary>Nature d'un frais ; Inscription conditionne la validation de l'inscription (SC-04).</summary>
public enum TypeFrais
{
    Inscription,
    Scolarite,
    Cantine,
    Transport,
    Tenue,
    Fournitures,
    Examen,
    Autre,
}
