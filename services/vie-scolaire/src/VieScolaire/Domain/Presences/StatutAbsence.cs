namespace VieScolaire.Domain.Presences;

public enum StatutAbsence
{
    NonJustifiee,
    JustificatifDepose,
    Justifiee,
    JustificatifRefuse,

    /// <summary>L'élève est arrivé en retard : l'absence de l'appel est retirée.</summary>
    ConvertieEnRetard,
}
