namespace Finance.Application.Tarification.Queries.ListerGrilles;

/// <summary>Montant total en XOF, réparti sur NombreEcheances.</summary>
public sealed record LigneGrilleDto(string Type, string Libelle, long Montant, int NombreEcheances, bool Obligatoire);
