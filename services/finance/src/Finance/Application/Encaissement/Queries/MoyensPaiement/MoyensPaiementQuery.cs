using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Queries.MoyensPaiement;

/// <summary>Les trois opérateurs Mobile Money et leur réglage par l'école (par défaut : ouverts partout, sans frais).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Comptable, Roles.Caissier, Roles.Parent)]
public sealed record MoyensPaiementQuery : IQuery<Result<IReadOnlyList<MoyenPaiementDto>>>;
