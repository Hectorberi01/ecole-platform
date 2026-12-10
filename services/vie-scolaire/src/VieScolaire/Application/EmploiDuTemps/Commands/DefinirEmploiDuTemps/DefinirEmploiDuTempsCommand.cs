using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;

/// <summary>Créneaux de la semaine type de la classe (Enseignant = compte de l'enseignant). Renvoie l'identifiant de l'emploi du temps.</summary>
[Autoriser(Roles.Censeur)]
public sealed record DefinirEmploiDuTempsCommand(Guid ClasseId, Guid AnneeScolaireId, IReadOnlyList<CreneauSaisi> Creneaux) : ICommand<Result<Guid>>;
