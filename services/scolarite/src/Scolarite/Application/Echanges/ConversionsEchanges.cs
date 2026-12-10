using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static LienFamilial VersDomaine(this LienFamilialDto valeur) =>
        valeur switch
        {
            LienFamilialDto.Pere => LienFamilial.Pere,
            LienFamilialDto.Mere => LienFamilial.Mere,
            LienFamilialDto.TuteurLegal => LienFamilial.TuteurLegal,
            LienFamilialDto.GrandParent => LienFamilial.GrandParent,
            LienFamilialDto.OncleOuTante => LienFamilial.OncleOuTante,
            LienFamilialDto.Autre => LienFamilial.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static LienFamilialDto VersDto(this LienFamilial valeur) =>
        valeur switch
        {
            LienFamilial.Pere => LienFamilialDto.Pere,
            LienFamilial.Mere => LienFamilialDto.Mere,
            LienFamilial.TuteurLegal => LienFamilialDto.TuteurLegal,
            LienFamilial.GrandParent => LienFamilialDto.GrandParent,
            LienFamilial.OncleOuTante => LienFamilialDto.OncleOuTante,
            LienFamilial.Autre => LienFamilialDto.Autre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static Niveau VersDomaine(this NiveauDto valeur) =>
        valeur switch
        {
            NiveauDto.Maternelle1 => Niveau.Maternelle1,
            NiveauDto.Maternelle2 => Niveau.Maternelle2,
            NiveauDto.CI => Niveau.CI,
            NiveauDto.CP => Niveau.CP,
            NiveauDto.CE1 => Niveau.CE1,
            NiveauDto.CE2 => Niveau.CE2,
            NiveauDto.CM1 => Niveau.CM1,
            NiveauDto.CM2 => Niveau.CM2,
            NiveauDto.Sixieme => Niveau.Sixieme,
            NiveauDto.Cinquieme => Niveau.Cinquieme,
            NiveauDto.Quatrieme => Niveau.Quatrieme,
            NiveauDto.Troisieme => Niveau.Troisieme,
            NiveauDto.Seconde => Niveau.Seconde,
            NiveauDto.Premiere => Niveau.Premiere,
            NiveauDto.Terminale => Niveau.Terminale,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static NiveauDto VersDto(this Niveau valeur) =>
        valeur switch
        {
            Niveau.Maternelle1 => NiveauDto.Maternelle1,
            Niveau.Maternelle2 => NiveauDto.Maternelle2,
            Niveau.CI => NiveauDto.CI,
            Niveau.CP => NiveauDto.CP,
            Niveau.CE1 => NiveauDto.CE1,
            Niveau.CE2 => NiveauDto.CE2,
            Niveau.CM1 => NiveauDto.CM1,
            Niveau.CM2 => NiveauDto.CM2,
            Niveau.Sixieme => NiveauDto.Sixieme,
            Niveau.Cinquieme => NiveauDto.Cinquieme,
            Niveau.Quatrieme => NiveauDto.Quatrieme,
            Niveau.Troisieme => NiveauDto.Troisieme,
            Niveau.Seconde => NiveauDto.Seconde,
            Niveau.Premiere => NiveauDto.Premiere,
            Niveau.Terminale => NiveauDto.Terminale,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static Serie VersDomaine(this SerieDto valeur) =>
        valeur switch
        {
            SerieDto.A1 => Serie.A1,
            SerieDto.A2 => Serie.A2,
            SerieDto.B => Serie.B,
            SerieDto.C => Serie.C,
            SerieDto.D => Serie.D,
            SerieDto.E => Serie.E,
            SerieDto.F1 => Serie.F1,
            SerieDto.F2 => Serie.F2,
            SerieDto.F3 => Serie.F3,
            SerieDto.F4 => Serie.F4,
            SerieDto.G1 => Serie.G1,
            SerieDto.G2 => Serie.G2,
            SerieDto.G3 => Serie.G3,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static SerieDto VersDto(this Serie valeur) =>
        valeur switch
        {
            Serie.A1 => SerieDto.A1,
            Serie.A2 => SerieDto.A2,
            Serie.B => SerieDto.B,
            Serie.C => SerieDto.C,
            Serie.D => SerieDto.D,
            Serie.E => SerieDto.E,
            Serie.F1 => SerieDto.F1,
            Serie.F2 => SerieDto.F2,
            Serie.F3 => SerieDto.F3,
            Serie.F4 => SerieDto.F4,
            Serie.G1 => SerieDto.G1,
            Serie.G2 => SerieDto.G2,
            Serie.G3 => SerieDto.G3,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static Sexe VersDomaine(this SexeDto valeur) =>
        valeur switch
        {
            SexeDto.Masculin => Sexe.Masculin,
            SexeDto.Feminin => Sexe.Feminin,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static SexeDto VersDto(this Sexe valeur) =>
        valeur switch
        {
            Sexe.Masculin => SexeDto.Masculin,
            Sexe.Feminin => SexeDto.Feminin,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypePeriode VersDomaine(this TypePeriodeDto valeur) =>
        valeur switch
        {
            TypePeriodeDto.Trimestre => TypePeriode.Trimestre,
            TypePeriodeDto.Semestre => TypePeriode.Semestre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypePeriodeDto VersDto(this TypePeriode valeur) =>
        valeur switch
        {
            TypePeriode.Trimestre => TypePeriodeDto.Trimestre,
            TypePeriode.Semestre => TypePeriodeDto.Semestre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
