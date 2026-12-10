using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Programme;

/// <summary>Code partagé avec RH (affectations) : MATHS, FRANCAIS, SVT, PCT...</summary>
public sealed class CodeMatiere : ValueObject
{
    private CodeMatiere(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<CodeMatiere> Depuis(string valeur)
    {
        var code = (valeur ?? string.Empty).Trim().ToUpperInvariant();
        return code.Length is >= 2 and <= 20 && code.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') ? new CodeMatiere(code) : ProgrammeErrors.CodeMatiereInvalide;
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
