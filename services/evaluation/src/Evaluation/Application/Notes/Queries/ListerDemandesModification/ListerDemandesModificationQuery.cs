using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Queries.ListerDemandesModification;

/// <summary>Demandes de modification de note, en attente d'abord.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Enseignant)]
public sealed record ListerDemandesModificationQuery : IQuery<Result<IReadOnlyList<DemandeModificationDto>>>;
