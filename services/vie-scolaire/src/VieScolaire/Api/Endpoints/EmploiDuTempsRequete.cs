using VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;

namespace VieScolaire.Api.Endpoints;

public sealed record EmploiDuTempsRequete(Guid AnneeScolaireId, IReadOnlyList<CreneauSaisi> Creneaux);
