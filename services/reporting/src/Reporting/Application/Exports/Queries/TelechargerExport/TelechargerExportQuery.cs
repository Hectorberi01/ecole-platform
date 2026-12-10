using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Reporting.Application.Exports.Queries.TelechargerExport;

/// <summary>Rapport produit par PlanifierExport, rendu à celui qui l'a demandé.</summary>
[Autoriser(Roles.Directeur, Roles.Comptable, Roles.Fondateur)]
public sealed record TelechargerExportQuery(Guid ExportId) : IQuery<Result<Fichier>>;
