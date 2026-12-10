namespace Communication.Contracts.V1;

/// <summary>Topic annonce : Cible = Ecole, Classes, Parents ou Personnel.</summary>
public sealed record AnnoncePubliee(Guid AnnonceId, string Cible, DateTimeOffset PublieeLe);
