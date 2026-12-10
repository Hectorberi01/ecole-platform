using VieScolaire.Application.Presences.Commands.ValiderAppel;

namespace VieScolaire.Api.Endpoints;

public sealed record AppelRequete(DateTimeOffset SaisieLe, IReadOnlyList<PresenceSaisie> Presences);
