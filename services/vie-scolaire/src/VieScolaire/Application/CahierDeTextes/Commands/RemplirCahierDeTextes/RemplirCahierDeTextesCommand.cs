using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.CahierDeTextes.Commands.RemplirCahierDeTextes;

/// <summary>Contenu de la séance, avec un devoir éventuel (date de remise après la séance).</summary>
[Autoriser(Roles.Enseignant)]
public sealed record RemplirCahierDeTextesCommand(Guid ClasseId, string Matiere, DateOnly Date, string Contenu, Guid? SeanceId = null, DevoirSaisi? Devoir = null)
    : ICommand<Result<Guid>>;
