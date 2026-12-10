using Communication.Application.Echanges;

namespace Communication.Application.Preferences.Commands.ModifierPreferences;

/// <summary>Evenement nul : tous les événements.</summary>
public sealed record ChoixCanal(CanalDto Canal, EvenementDeclencheurDto? Evenement, bool Accepte);
