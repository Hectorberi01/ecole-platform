using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;

/// <summary>Devoirs de la classe à rendre à partir d'aujourd'hui.</summary>
[Autoriser(Roles.Eleve, Roles.Parent)]
public sealed record DevoirsAFaireQuery(Guid EleveId) : IQuery<Result<IReadOnlyList<DevoirDto>>>, IConcerneEleve;
