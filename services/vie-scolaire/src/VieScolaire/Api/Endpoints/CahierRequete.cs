using VieScolaire.Application.CahierDeTextes.Commands.RemplirCahierDeTextes;

namespace VieScolaire.Api.Endpoints;

public sealed record CahierRequete(Guid ClasseId, string Matiere, DateOnly Date, string Contenu, DevoirSaisi? Devoir = null);
