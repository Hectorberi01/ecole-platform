using BuildingBlocks.Domain;

namespace Identite.Domain.Comptes;

/// <summary>Fiche d'élève (identifiant dans son école) dont l'utilisateur est le titulaire.</summary>
public sealed record EleveLie(EcoleId Ecole, Guid Eleve);
