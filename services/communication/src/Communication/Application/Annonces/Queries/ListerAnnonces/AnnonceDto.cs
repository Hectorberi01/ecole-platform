namespace Communication.Application.Annonces.Queries.ListerAnnonces;

/// <summary>Cible : Ecole, Classes, Parents ou Personnel ; Classes renseigné pour la cible Classes.</summary>
public sealed record AnnonceDto(Guid Id, string Titre, string Corps, string Cible, IReadOnlyList<Guid> Classes, Guid AuteurId, DateTimeOffset PublieeLe);
