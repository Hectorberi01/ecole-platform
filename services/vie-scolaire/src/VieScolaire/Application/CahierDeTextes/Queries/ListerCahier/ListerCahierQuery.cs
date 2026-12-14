using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;

/// <summary>Entrées du cahier de textes entre deux dates, avec leurs devoirs.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Enseignant, Roles.Surveillant)]
public sealed record ListerCahierQuery(DateOnly Du, DateOnly Au) : IQuery<Result<IReadOnlyList<EntreeCahierDto>>>;
