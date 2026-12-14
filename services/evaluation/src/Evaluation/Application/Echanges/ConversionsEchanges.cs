using Evaluation.Domain.ConseilDeClasse;
using Evaluation.Domain.Notes;

namespace Evaluation.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static TypeDecision VersDomaine(this TypeDecisionDto valeur) =>
        valeur switch
        {
            TypeDecisionDto.Felicitations => TypeDecision.Felicitations,
            TypeDecisionDto.Encouragements => TypeDecision.Encouragements,
            TypeDecisionDto.TableauDHonneur => TypeDecision.TableauDHonneur,
            TypeDecisionDto.Avertissement => TypeDecision.Avertissement,
            TypeDecisionDto.Blame => TypeDecision.Blame,
            TypeDecisionDto.Passage => TypeDecision.Passage,
            TypeDecisionDto.Redoublement => TypeDecision.Redoublement,
            TypeDecisionDto.Exclusion => TypeDecision.Exclusion,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static CategorieDecision VersDomaine(this CategorieDecisionDto valeur) =>
        valeur switch
        {
            CategorieDecisionDto.Distinction => CategorieDecision.Distinction,
            CategorieDecisionDto.Sanction => CategorieDecision.Sanction,
            CategorieDecisionDto.Orientation => CategorieDecision.Orientation,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static CategorieDecisionDto VersDto(this CategorieDecision valeur) =>
        valeur switch
        {
            CategorieDecision.Distinction => CategorieDecisionDto.Distinction,
            CategorieDecision.Sanction => CategorieDecisionDto.Sanction,
            CategorieDecision.Orientation => CategorieDecisionDto.Orientation,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeDecisionDto VersDto(this TypeDecision valeur) =>
        valeur switch
        {
            TypeDecision.Felicitations => TypeDecisionDto.Felicitations,
            TypeDecision.Encouragements => TypeDecisionDto.Encouragements,
            TypeDecision.TableauDHonneur => TypeDecisionDto.TableauDHonneur,
            TypeDecision.Avertissement => TypeDecisionDto.Avertissement,
            TypeDecision.Blame => TypeDecisionDto.Blame,
            TypeDecision.Passage => TypeDecisionDto.Passage,
            TypeDecision.Redoublement => TypeDecisionDto.Redoublement,
            TypeDecision.Exclusion => TypeDecisionDto.Exclusion,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeEvaluation VersDomaine(this TypeEvaluationDto valeur) =>
        valeur switch
        {
            TypeEvaluationDto.Interrogation => TypeEvaluation.Interrogation,
            TypeEvaluationDto.Devoir => TypeEvaluation.Devoir,
            TypeEvaluationDto.Composition => TypeEvaluation.Composition,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeEvaluationDto VersDto(this TypeEvaluation valeur) =>
        valeur switch
        {
            TypeEvaluation.Interrogation => TypeEvaluationDto.Interrogation,
            TypeEvaluation.Devoir => TypeEvaluationDto.Devoir,
            TypeEvaluation.Composition => TypeEvaluationDto.Composition,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
