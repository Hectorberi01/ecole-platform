using Rh.Domain.Contrats;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static TypeConge VersDomaine(this TypeCongeDto valeur) =>
        valeur switch
        {
            TypeCongeDto.Annuel => TypeConge.Annuel,
            TypeCongeDto.Maladie => TypeConge.Maladie,
            TypeCongeDto.Maternite => TypeConge.Maternite,
            TypeCongeDto.Paternite => TypeConge.Paternite,
            TypeCongeDto.SansSolde => TypeConge.SansSolde,
            TypeCongeDto.Exceptionnel => TypeConge.Exceptionnel,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeCongeDto VersDto(this TypeConge valeur) =>
        valeur switch
        {
            TypeConge.Annuel => TypeCongeDto.Annuel,
            TypeConge.Maladie => TypeCongeDto.Maladie,
            TypeConge.Maternite => TypeCongeDto.Maternite,
            TypeConge.Paternite => TypeCongeDto.Paternite,
            TypeConge.SansSolde => TypeCongeDto.SansSolde,
            TypeConge.Exceptionnel => TypeCongeDto.Exceptionnel,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeContrat VersDomaine(this TypeContratDto valeur) =>
        valeur switch
        {
            TypeContratDto.Titulaire => TypeContrat.Titulaire,
            TypeContratDto.Cdd => TypeContrat.Cdd,
            TypeContratDto.Vacataire => TypeContrat.Vacataire,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeContratDto VersDto(this TypeContrat valeur) =>
        valeur switch
        {
            TypeContrat.Titulaire => TypeContratDto.Titulaire,
            TypeContrat.Cdd => TypeContratDto.Cdd,
            TypeContrat.Vacataire => TypeContratDto.Vacataire,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypePoste VersDomaine(this TypePosteDto valeur) =>
        valeur switch
        {
            TypePosteDto.Enseignant => TypePoste.Enseignant,
            TypePosteDto.Direction => TypePoste.Direction,
            TypePosteDto.Censorat => TypePoste.Censorat,
            TypePosteDto.Secretariat => TypePoste.Secretariat,
            TypePosteDto.Intendance => TypePoste.Intendance,
            TypePosteDto.Comptabilite => TypePoste.Comptabilite,
            TypePosteDto.Caisse => TypePoste.Caisse,
            TypePosteDto.Surveillance => TypePoste.Surveillance,
            TypePosteDto.Entretien => TypePoste.Entretien,
            TypePosteDto.Gardiennage => TypePoste.Gardiennage,
            TypePosteDto.Autre => TypePoste.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypePosteDto VersDto(this TypePoste valeur) =>
        valeur switch
        {
            TypePoste.Enseignant => TypePosteDto.Enseignant,
            TypePoste.Direction => TypePosteDto.Direction,
            TypePoste.Censorat => TypePosteDto.Censorat,
            TypePoste.Secretariat => TypePosteDto.Secretariat,
            TypePoste.Intendance => TypePosteDto.Intendance,
            TypePoste.Comptabilite => TypePosteDto.Comptabilite,
            TypePoste.Caisse => TypePosteDto.Caisse,
            TypePoste.Surveillance => TypePosteDto.Surveillance,
            TypePoste.Entretien => TypePosteDto.Entretien,
            TypePoste.Gardiennage => TypePosteDto.Gardiennage,
            TypePoste.Autre => TypePosteDto.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
