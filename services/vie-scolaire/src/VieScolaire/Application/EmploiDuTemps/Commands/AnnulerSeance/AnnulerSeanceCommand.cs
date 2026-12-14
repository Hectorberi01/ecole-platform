using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Commands.AnnulerSeance;

/// <summary>Séance prévue annulée (absence de l'enseignant, sortie...), avec son motif : plus d'appel ce jour-là.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur, Roles.Surveillant)]
public sealed record AnnulerSeanceCommand(Guid SeanceId, string Motif) : ICommand<Result>;
