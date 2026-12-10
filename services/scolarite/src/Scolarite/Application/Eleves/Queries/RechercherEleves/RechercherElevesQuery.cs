using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Queries.RechercherEleves;

/// <summary>Recherche sur le nom, les prénoms ou le matricule ; filtres classe et année.</summary>
[Autoriser(Roles.Secretaire, Roles.Directeur)]
public sealed record RechercherElevesQuery(Pagination Pagination, string? Recherche = null, Guid? ClasseId = null, Guid? AnneeScolaireId = null)
    : IQuery<Result<Page<EleveResumeDto>>>;
