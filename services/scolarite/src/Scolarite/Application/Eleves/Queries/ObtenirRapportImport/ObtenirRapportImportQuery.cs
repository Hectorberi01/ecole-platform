using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Eleves.Commands.ImporterEleves;

namespace Scolarite.Application.Eleves.Queries.ObtenirRapportImport;

/// <summary>Rapport d'un import d'élèves de l'école courante.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record ObtenirRapportImportQuery(Guid ImportId) : IQuery<Result<RapportImport>>;
