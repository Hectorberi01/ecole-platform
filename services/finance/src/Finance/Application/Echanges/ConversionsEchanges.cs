using Finance.Domain.Depenses;
using Finance.Domain.Encaissement;
using Finance.Domain.Recouvrement;
using Finance.Domain.Tarification;

namespace Finance.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static CategorieDepense VersDomaine(this CategorieDepenseDto valeur) =>
        valeur switch
        {
            CategorieDepenseDto.Fournitures => CategorieDepense.Fournitures,
            CategorieDepenseDto.Entretien => CategorieDepense.Entretien,
            CategorieDepenseDto.Energie => CategorieDepense.Energie,
            CategorieDepenseDto.Loyer => CategorieDepense.Loyer,
            CategorieDepenseDto.Transport => CategorieDepense.Transport,
            CategorieDepenseDto.Alimentation => CategorieDepense.Alimentation,
            CategorieDepenseDto.Equipement => CategorieDepense.Equipement,
            CategorieDepenseDto.Communication => CategorieDepense.Communication,
            CategorieDepenseDto.Salaires => CategorieDepense.Salaires,
            CategorieDepenseDto.Autre => CategorieDepense.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static CategorieDepenseDto VersDto(this CategorieDepense valeur) =>
        valeur switch
        {
            CategorieDepense.Fournitures => CategorieDepenseDto.Fournitures,
            CategorieDepense.Entretien => CategorieDepenseDto.Entretien,
            CategorieDepense.Energie => CategorieDepenseDto.Energie,
            CategorieDepense.Loyer => CategorieDepenseDto.Loyer,
            CategorieDepense.Transport => CategorieDepenseDto.Transport,
            CategorieDepense.Alimentation => CategorieDepenseDto.Alimentation,
            CategorieDepense.Equipement => CategorieDepenseDto.Equipement,
            CategorieDepense.Communication => CategorieDepenseDto.Communication,
            CategorieDepense.Salaires => CategorieDepenseDto.Salaires,
            CategorieDepense.Autre => CategorieDepenseDto.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static Operateur VersDomaine(this OperateurDto valeur) =>
        valeur switch
        {
            OperateurDto.Mtn => Operateur.Mtn,
            OperateurDto.Moov => Operateur.Moov,
            OperateurDto.Celtiis => Operateur.Celtiis,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static OperateurDto VersDto(this Operateur valeur) =>
        valeur switch
        {
            Operateur.Mtn => OperateurDto.Mtn,
            Operateur.Moov => OperateurDto.Moov,
            Operateur.Celtiis => OperateurDto.Celtiis,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeFrais VersDomaine(this TypeFraisDto valeur) =>
        valeur switch
        {
            TypeFraisDto.Inscription => TypeFrais.Inscription,
            TypeFraisDto.Scolarite => TypeFrais.Scolarite,
            TypeFraisDto.Cantine => TypeFrais.Cantine,
            TypeFraisDto.Transport => TypeFrais.Transport,
            TypeFraisDto.Tenue => TypeFrais.Tenue,
            TypeFraisDto.Fournitures => TypeFrais.Fournitures,
            TypeFraisDto.Examen => TypeFrais.Examen,
            TypeFraisDto.Autre => TypeFrais.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeFraisDto VersDto(this TypeFrais valeur) =>
        valeur switch
        {
            TypeFrais.Inscription => TypeFraisDto.Inscription,
            TypeFrais.Scolarite => TypeFraisDto.Scolarite,
            TypeFrais.Cantine => TypeFraisDto.Cantine,
            TypeFrais.Transport => TypeFraisDto.Transport,
            TypeFrais.Tenue => TypeFraisDto.Tenue,
            TypeFrais.Fournitures => TypeFraisDto.Fournitures,
            TypeFrais.Examen => TypeFraisDto.Examen,
            TypeFrais.Autre => TypeFraisDto.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeReduction VersDomaine(this TypeReductionDto valeur) =>
        valeur switch
        {
            TypeReductionDto.Fratrie => TypeReduction.Fratrie,
            TypeReductionDto.EnfantDuPersonnel => TypeReduction.EnfantDuPersonnel,
            TypeReductionDto.Bourse => TypeReduction.Bourse,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeReductionDto VersDto(this TypeReduction valeur) =>
        valeur switch
        {
            TypeReduction.Fratrie => TypeReductionDto.Fratrie,
            TypeReduction.EnfantDuPersonnel => TypeReductionDto.EnfantDuPersonnel,
            TypeReduction.Bourse => TypeReductionDto.Bourse,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static ResultatAppel VersDomaine(this ResultatAppelDto valeur) =>
        valeur switch
        {
            ResultatAppelDto.Joint => ResultatAppel.Joint,
            ResultatAppelDto.PasDeReponse => ResultatAppel.PasDeReponse,
            ResultatAppelDto.NumeroErrone => ResultatAppel.NumeroErrone,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static ResultatAppelDto VersDto(this ResultatAppel valeur) =>
        valeur switch
        {
            ResultatAppel.Joint => ResultatAppelDto.Joint,
            ResultatAppel.PasDeReponse => ResultatAppelDto.PasDeReponse,
            ResultatAppel.NumeroErrone => ResultatAppelDto.NumeroErrone,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
