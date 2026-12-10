using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Echanges;

namespace Communication.Application.Preferences.Commands.ModifierPreferences;

/// <summary>Langue des messages, et désinscription (ou réinscription) d'un canal, pour un événement ou pour tous.</summary>
[Autoriser]
public sealed record ModifierPreferencesCommand(LangueDto Langue, IReadOnlyList<ChoixCanal> Choix) : ICommand<Result>;
