namespace Identite.Application.Sessions.Commands.ConnexionDev;

/// <summary>Données de démonstration (développement) : écoles disponibles à la connexion factice.</summary>
public sealed class DemoOptions
{
    public const string SectionName = "Demo";

    public IList<DemoEcole> Ecoles { get; init; } = [];
}
