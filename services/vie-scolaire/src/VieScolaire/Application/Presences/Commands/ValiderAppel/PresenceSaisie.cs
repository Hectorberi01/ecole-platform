using VieScolaire.Application.Echanges;

namespace VieScolaire.Application.Presences.Commands.ValiderAppel;

public sealed record PresenceSaisie(Guid EleveId, EtatPresenceDto Etat, int? MinutesRetard = null);
