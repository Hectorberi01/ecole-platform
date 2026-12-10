using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Echanges;

namespace Communication.Application.Annonces.Commands.PublierAnnonce;

/// <summary>Rédigée et publiée d'un coup ; Classes pour la cible Classes.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record PublierAnnonceCommand(string Titre, string Corps, TypeCibleDto Cible, IReadOnlyList<Guid>? Classes = null) : ICommand<Result<Guid>>;
