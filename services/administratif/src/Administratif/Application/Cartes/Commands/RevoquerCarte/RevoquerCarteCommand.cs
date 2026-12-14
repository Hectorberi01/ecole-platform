using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Cartes.Commands.RevoquerCarte;

/// <summary>Carte perdue ou volée : elle ne passe plus à la vérification.</summary>
[Autoriser(Roles.Directeur, Roles.Secretaire)]
public sealed record RevoquerCarteCommand(Guid EleveId, Guid AnneeScolaireId) : ICommand<Result>;
