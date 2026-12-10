using Evaluation.Domain.Calcul;
using Evaluation.Domain.Programme;

namespace Evaluation.Domain.Bulletins;

/// <summary>Résultat du calcul pour une matière, fourni à la génération du bulletin.</summary>
public sealed record LigneCalculee(CodeMatiere Matiere, string Libelle, Coefficient Coefficient, Moyenne? Moyenne, Rang? Rang);
