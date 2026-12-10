using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Application.HorsLigne;

namespace VieScolaire.Application.Presences.Commands.ValiderAppel;

/// <summary>Appel validé (hors ligne possible) : absences signalées aux parents, retards comptés, séance effectuée (heures de l'enseignant).</summary>
[Autoriser(Roles.Enseignant, Roles.Surveillant)]
public sealed record ValiderAppelCommand(Guid IdentifiantClient, DateTimeOffset SaisieLe, Guid SeanceId, IReadOnlyList<PresenceSaisie> Presences)
    : ICommand<Result>, ICommandeHorsLigne;
