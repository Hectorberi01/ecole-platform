namespace Scolarite.Application.Eleves.Commands.ImporterEleves;

/// <summary>Ligne : numéro dans le fichier (l'en-tête est la ligne 1).</summary>
public sealed record LigneEnErreur(int Ligne, string Erreur);
