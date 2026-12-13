using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Modeles.Queries.ListerModeles;

/// <summary>Un modèle par événement (sauf le code OTP) : texte de l'école s'il est personnalisé, sinon texte par défaut en français.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ListerModelesQuery : IQuery<Result<IReadOnlyList<ModeleDto>>>;
