using Communication.Application.Echanges;

namespace Communication.Application.Preferences.Queries.MesPreferences;

/// <summary>Evenement nul : le canal est refusé pour tous les événements.</summary>
public sealed record DesinscriptionDto(CanalDto Canal, EvenementDeclencheurDto? Evenement);

public sealed record MesPreferencesDto(LangueDto Langue, IReadOnlyList<DesinscriptionDto> Desinscriptions);
