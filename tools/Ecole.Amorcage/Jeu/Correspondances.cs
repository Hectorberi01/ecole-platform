using System.Globalization;
using System.Text;

namespace Ecole.Amorcage.Jeu;

/// <summary>Valeurs du jeu de démo traduites vers celles de l'API.</summary>
public static class Correspondances
{
    public static string Niveau(string niveau) => niveau switch
    {
        "Maternelle" => "Maternelle2",
        "6e" => "Sixieme",
        "5e" => "Cinquieme",
        "4e" => "Quatrieme",
        "3e" => "Troisieme",
        "2nde" => "Seconde",
        "1ère" => "Premiere",
        "Tle" => "Terminale",
        _ => niveau,
    };

    /// <summary>Code matière commun à RH, Évaluation et Vie scolaire (2 à 20 lettres, chiffres ou tirets).</summary>
    public static string Matiere(string matiere) => matiere switch
    {
        "Mathématiques" => "MATH",
        "Français" => "FRA",
        "Anglais" => "ANG",
        "SVT" => "SVT",
        "Physique-Chimie" => "PCT",
        "Histoire-Géographie" => "HG",
        "EPS" => "EPS",
        "Toutes matières" => "POLYVALENT",
        _ => Ascii(matiere).ToUpperInvariant(),
    };

    public static string Lien(string lien) => lien switch
    {
        "Père" => "Pere",
        "Mère" => "Mere",
        _ => "TuteurLegal",
    };

    /// <summary>Poste RH (TypePosteDto) et rôle de l'application (RoleUtilisateurDto, nul : pas de compte).</summary>
    public static (string Poste, string? Role) Poste(string poste) => poste switch
    {
        "Enseignant" => ("Enseignant", "Enseignant"),
        "Caissier" => ("Caisse", "Caissier"),
        "Secrétaire" => ("Secretariat", "Secretaire"),
        "Comptable" => ("Comptabilite", "Comptable"),
        "Surveillant" => ("Surveillance", "Surveillant"),
        "Entretien" => ("Entretien", null),
        "Gardiennage" => ("Gardiennage", null),
        _ => ("Autre", null),
    };

    /// <summary>"Rodrigue Hounkpatin" : prénoms puis nom de famille (dernier mot).</summary>
    public static (string Prenoms, string Nom) Personne(string nomComplet)
    {
        var mots = nomComplet.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return mots.Length < 2 ? (nomComplet, nomComplet) : (string.Join(' ', mots[..^1]), mots[^1]);
    }

    /// <summary>prenom.nom@leslauriers.bj, sans accents.</summary>
    public static string Email(string nomComplet)
    {
        var (prenoms, nom) = Personne(nomComplet);
        return $"{Ascii(prenoms.Split(' ')[0])}.{Ascii(nom)}@leslauriers.bj";
    }

    private static string Ascii(string texte)
    {
        var sb = new StringBuilder();
        foreach (var c in texte.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsAsciiLetterOrDigit(c))
            {
                sb.Append(char.ToLowerInvariant(c));
            }
        }

        return sb.ToString();
    }
}
