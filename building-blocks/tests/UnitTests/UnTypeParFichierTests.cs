using System.Text.RegularExpressions;

namespace BuildingBlocks.UnitTests;

/// <summary>Un fichier .cs = un seul type de premier niveau. Les namespaces de fichier rendent la règle lisible : un type imbriqué est indenté.</summary>
public sealed partial class UnTypeParFichierTests
{
    private static readonly string[] DossiersIgnores = ["bin", "obj", "Migrations", "clients", ".agent", "node_modules"];

    [Fact]
    public void Chaque_fichier_source_ne_declare_qu_un_type()
    {
        var racine = RacineDuDepot();
        racine.ShouldNotBeNull("EcolePlatform.sln introuvable depuis le dossier du test.");

        var fautifs = Directory.EnumerateFiles(racine, "*.cs", SearchOption.AllDirectories)
            .Select(fichier => Path.GetRelativePath(racine, fichier))
            .Where(chemin => !chemin.Split(Path.DirectorySeparatorChar).Any(DossiersIgnores.Contains))
            .Select(chemin => (Chemin: chemin, Types: DeclarationDeType().Matches(File.ReadAllText(Path.Combine(racine, chemin))).Count))
            .Where(f => f.Types > 1)
            .Select(f => $"{f.Chemin} : {f.Types} types")
            .ToList();

        fautifs.ShouldBeEmpty();
    }

    private static string? RacineDuDepot()
    {
        for (var dossier = new DirectoryInfo(AppContext.BaseDirectory); dossier is not null; dossier = dossier.Parent)
        {
            if (File.Exists(Path.Combine(dossier.FullName, "EcolePlatform.sln")))
            {
                return dossier.FullName;
            }
        }

        return null;
    }

    /// <summary>Déclaration en colonne 0 : type de premier niveau.</summary>
    [GeneratedRegex(@"^(?:(?:public|internal|file|static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*(?:record\s+struct|record\s+class|class|record|struct|interface|enum|delegate)\s", RegexOptions.Multiline)]
    private static partial Regex DeclarationDeType();
}
