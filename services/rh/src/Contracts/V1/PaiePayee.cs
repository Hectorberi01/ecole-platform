namespace Rh.Contracts.V1;

/// <summary>Topic paie : Finance peut passer l'écriture de paiement.</summary>
public sealed record PaiePayee(Guid PeriodeDePaieId, int Annee, int Mois, DateTimeOffset PayeeLe);
