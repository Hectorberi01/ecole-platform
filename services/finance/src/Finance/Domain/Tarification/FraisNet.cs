using BuildingBlocks.Domain;

namespace Finance.Domain.Tarification;

/// <summary>Frais dû par un élève après réduction ; Reduction indique la réduction appliquée.</summary>
public sealed record FraisNet(TypeFrais Type, string Libelle, Money Brut, Money Net, int NombreEcheances, TypeReduction? Reduction);
