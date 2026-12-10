using Rh.Application.Echanges;

namespace Rh.Api.Endpoints;

/// <summary>Montants en XOF : salaire mensuel, ou taux horaire pour un vacataire.</summary>
public sealed record ContratRequete(TypeContratDto Type, DateOnly Debut, DateOnly? Fin, long? SalaireMensuel, long? TauxHoraire);
