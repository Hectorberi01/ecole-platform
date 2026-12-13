namespace Finance.Application.Caisse.Queries.SessionCourante;

/// <summary>Montants en XOF.</summary>
public sealed record SessionCaisseDto(Guid Id, string Poste, long FondInitial, DateTimeOffset OuverteLe, long Encaisse);
