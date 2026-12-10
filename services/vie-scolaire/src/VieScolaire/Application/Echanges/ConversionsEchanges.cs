using VieScolaire.Domain.Discipline;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static EtatPresence VersDomaine(this EtatPresenceDto valeur) =>
        valeur switch
        {
            EtatPresenceDto.Present => EtatPresence.Present,
            EtatPresenceDto.Absent => EtatPresence.Absent,
            EtatPresenceDto.Retard => EtatPresence.Retard,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static EtatPresenceDto VersDto(this EtatPresence valeur) =>
        valeur switch
        {
            EtatPresence.Present => EtatPresenceDto.Present,
            EtatPresence.Absent => EtatPresenceDto.Absent,
            EtatPresence.Retard => EtatPresenceDto.Retard,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static JourSemaine VersDomaine(this JourSemaineDto valeur) =>
        valeur switch
        {
            JourSemaineDto.Lundi => JourSemaine.Lundi,
            JourSemaineDto.Mardi => JourSemaine.Mardi,
            JourSemaineDto.Mercredi => JourSemaine.Mercredi,
            JourSemaineDto.Jeudi => JourSemaine.Jeudi,
            JourSemaineDto.Vendredi => JourSemaine.Vendredi,
            JourSemaineDto.Samedi => JourSemaine.Samedi,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static JourSemaineDto VersDto(this JourSemaine valeur) =>
        valeur switch
        {
            JourSemaine.Lundi => JourSemaineDto.Lundi,
            JourSemaine.Mardi => JourSemaineDto.Mardi,
            JourSemaine.Mercredi => JourSemaineDto.Mercredi,
            JourSemaine.Jeudi => JourSemaineDto.Jeudi,
            JourSemaine.Vendredi => JourSemaineDto.Vendredi,
            JourSemaine.Samedi => JourSemaineDto.Samedi,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeSanction VersDomaine(this TypeSanctionDto valeur) =>
        valeur switch
        {
            TypeSanctionDto.Avertissement => TypeSanction.Avertissement,
            TypeSanctionDto.Retenue => TypeSanction.Retenue,
            TypeSanctionDto.TravailDInteretGeneral => TypeSanction.TravailDInteretGeneral,
            TypeSanctionDto.ExclusionTemporaire => TypeSanction.ExclusionTemporaire,
            TypeSanctionDto.ExclusionDefinitive => TypeSanction.ExclusionDefinitive,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeSanctionDto VersDto(this TypeSanction valeur) =>
        valeur switch
        {
            TypeSanction.Avertissement => TypeSanctionDto.Avertissement,
            TypeSanction.Retenue => TypeSanctionDto.Retenue,
            TypeSanction.TravailDInteretGeneral => TypeSanctionDto.TravailDInteretGeneral,
            TypeSanction.ExclusionTemporaire => TypeSanctionDto.ExclusionTemporaire,
            TypeSanction.ExclusionDefinitive => TypeSanctionDto.ExclusionDefinitive,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
