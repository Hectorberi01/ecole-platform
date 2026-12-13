using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Facturation.Queries.ListerEcheances;

/// <summary>Échéances non annulées de tous les élèves de l'école (soldes et impayés des listes).</summary>
[Autoriser(Roles.Caissier, Roles.Comptable, Roles.Directeur, Roles.Fondateur, Roles.Secretaire)]
public sealed record ListerEcheancesQuery : IQuery<Result<IReadOnlyList<EcheanceEleveDto>>>;
