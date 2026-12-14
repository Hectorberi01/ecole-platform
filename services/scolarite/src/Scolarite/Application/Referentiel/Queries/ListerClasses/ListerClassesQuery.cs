using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Referentiel.Queries.ListerClasses;

/// <summary>Classes de l'année (par défaut l'année ouverte), avec effectif et places libres.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ListerClassesQuery(Guid? AnneeScolaireId = null) : IQuery<Result<IReadOnlyList<ClasseDto>>>;
