using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Preferences.Queries.MesPreferences;

/// <summary>Langue et canaux refusés de l'utilisateur connecté ; sans préférence enregistrée : français, tout accepté.</summary>
[Autoriser]
public sealed record MesPreferencesQuery : IQuery<Result<MesPreferencesDto>>;
