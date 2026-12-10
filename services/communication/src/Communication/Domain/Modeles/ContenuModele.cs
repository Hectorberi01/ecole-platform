using System.Text;
using System.Text.RegularExpressions;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Domain.Notifications;

namespace Communication.Domain.Modeles;

/// <summary>Texte d'un modèle avec ses variables : « Bonjour, {{eleve}} est absent ce {{date}}. »</summary>
public sealed partial class ContenuModele : ValueObject
{
    public const int LongueurMaximale = 1000;

    private ContenuModele(string texte, IReadOnlyCollection<string> variables)
    {
        Texte = texte;
        Variables = variables;
    }

    public string Texte { get; }

    public IReadOnlyCollection<string> Variables { get; }

    public static Result<ContenuModele> Depuis(string texte)
    {
        if (string.IsNullOrWhiteSpace(texte) || texte.Length > LongueurMaximale)
        {
            return ModelesErrors.ContenuInvalide;
        }

        var accolades = texte.Split("{{").Length - 1;
        var variables = Variable().Matches(texte).Select(m => m.Groups[1].Value).Distinct().ToList();
        if (accolades != Variable().Matches(texte).Count || texte.Split("}}").Length - 1 != accolades)
        {
            return ModelesErrors.ContenuInvalide;
        }

        return new ContenuModele(texte.Trim(), variables.AsReadOnly());
    }

    public Result<string> Rendre(VariablesMessage valeurs)
    {
        ArgumentNullException.ThrowIfNull(valeurs);
        var manquante = Variables.FirstOrDefault(v => !valeurs.Valeurs.ContainsKey(v));
        if (manquante is not null)
        {
            return ModelesErrors.VariableManquante(manquante);
        }

        var rendu = new StringBuilder(Texte);
        foreach (var variable in Variables)
        {
            rendu.Replace("{{" + variable + "}}", valeurs.Valeurs[variable]);
        }

        return rendu.ToString();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Texte;
    }

    [GeneratedRegex(@"\{\{([a-z][a-z0-9_]*)\}\}", RegexOptions.CultureInvariant)]
    private static partial Regex Variable();
}
