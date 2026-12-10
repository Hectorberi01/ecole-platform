using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Commands.ValiderFeuilleDHeures;

/// <summary>Le censeur valide (ou rejette avec motif) les heures du mois d'un enseignant ; elles comptent alors dans la paie.</summary>
[Autoriser(Roles.Directeur)]
public sealed record ValiderFeuilleDHeuresCommand(Guid FeuilleId, bool Valide = true, string? MotifRejet = null) : ICommand<Result>;
