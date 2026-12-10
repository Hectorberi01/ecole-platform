namespace BuildingBlocks.Application.Securite;

/// <summary>Rôles de la plateforme (claim "role"), valables dans l'école du contexte courant.</summary>
public static class Roles
{
    public const string AdminPlateforme = "admin-plateforme";
    public const string Fondateur = "fondateur";
    public const string Directeur = "directeur";
    public const string Censeur = "censeur";
    public const string Secretaire = "secretaire";
    public const string Intendant = "intendant";
    public const string Caissier = "caissier";
    public const string Comptable = "comptable";
    public const string Enseignant = "enseignant";
    public const string Surveillant = "surveillant";
    public const string Parent = "parent";

    /// <summary>Parent dont l'enfant a quitté l'école : consultation de l'historique seulement.</summary>
    public const string ParentHistorique = "parent-historique";

    public const string Eleve = "eleve";

    public static IReadOnlyList<string> Tous { get; } =
        [AdminPlateforme, Fondateur, Directeur, Censeur, Secretaire, Intendant, Caissier, Comptable, Enseignant, Surveillant, Parent, Eleve];

    /// <summary>Tout le personnel de l'école (hors parent et élève).</summary>
    public static IReadOnlyList<string> Personnel { get; } = [Fondateur, Directeur, Censeur, Secretaire, Intendant, Caissier, Comptable, Enseignant, Surveillant];
}
