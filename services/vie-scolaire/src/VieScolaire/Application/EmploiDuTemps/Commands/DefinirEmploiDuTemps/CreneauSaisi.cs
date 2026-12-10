using VieScolaire.Application.Echanges;

namespace VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;

public sealed record CreneauSaisi(JourSemaineDto Jour, TimeOnly Debut, TimeOnly Fin, string Matiere, Guid Enseignant, string? Salle = null);
