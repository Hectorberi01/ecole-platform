namespace Communication.Application.Modeles.Queries.ListerModeles;

/// <summary>Evenement et Langue : valeurs de l'API (EvenementDeclencheurDto, LangueDto).</summary>
public sealed record ModeleDto(string Evenement, string Langue, string Texte, bool Personnalise);
