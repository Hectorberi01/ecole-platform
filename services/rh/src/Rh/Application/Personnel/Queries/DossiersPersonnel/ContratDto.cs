namespace Rh.Application.Personnel.Queries.DossiersPersonnel;

/// <summary>Montants en XOF : salaire mensuel, ou taux horaire pour un vacataire.</summary>
public sealed record ContratDto(Guid Id, string Type, long? SalaireMensuel, long? TauxHoraire, DateOnly Debut, DateOnly? Fin, bool EnCours);
