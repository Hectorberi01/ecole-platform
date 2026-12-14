using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Encaissement.Queries.MoyensPaiement;

namespace Finance.Application.Encaissement.Commands.ReglerMoyensPaiement;

/// <summary>Réglage Mobile Money de l'école : un opérateur absent de la liste garde son réglage.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Comptable)]
public sealed record ReglerMoyensPaiementCommand(IReadOnlyList<MoyenPaiementDto> Moyens) : ICommand<Result>;
