using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Echanges;

namespace Finance.Application.Recouvrement.Commands.NoterAppel;

/// <summary>Compte rendu d'un appel à la famille, avec une éventuelle date de paiement promise.</summary>
[Autoriser(Roles.Comptable, Roles.Caissier, Roles.Secretaire, Roles.Directeur, Roles.Fondateur)]
public sealed record NoterAppelCommand(Guid DossierId, ResultatAppelDto Resultat, string? Note, DateOnly? Promesse) : ICommand<Result>;
