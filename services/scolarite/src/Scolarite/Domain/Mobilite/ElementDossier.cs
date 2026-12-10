namespace Scolarite.Domain.Mobilite;

/// <summary>Ce qui peut suivre l'élève. Paiements, impayés, sanctions et données médicales n'en font JAMAIS partie.</summary>
public enum ElementDossier
{
    EtatCivil,
    Tuteurs,
    BulletinsPublies,
    DecisionsConseil,
    DocumentsOfficiels,
}
