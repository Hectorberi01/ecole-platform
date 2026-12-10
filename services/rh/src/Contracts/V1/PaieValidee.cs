namespace Rh.Contracts.V1;

/// <summary>Topic paie : masse salariale de l'école pour le mois (RE-01), jamais de salaire individuel.</summary>
public sealed record PaieValidee(Guid PeriodeDePaieId, int Annee, int Mois, long MasseSalariale, string Devise, int NombreBulletins, DateTimeOffset ValideeLe);
