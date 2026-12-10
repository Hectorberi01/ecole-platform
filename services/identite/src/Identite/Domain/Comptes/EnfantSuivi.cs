using BuildingBlocks.Domain;

namespace Identite.Domain.Comptes;

/// <summary>Élève (identifiant dans son école) dont l'utilisateur est tuteur.</summary>
public sealed record EnfantSuivi(EcoleId Ecole, Guid Eleve);
