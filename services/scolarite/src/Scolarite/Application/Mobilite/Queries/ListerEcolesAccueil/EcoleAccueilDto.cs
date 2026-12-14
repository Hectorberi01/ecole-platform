namespace Scolarite.Application.Mobilite.Queries.ListerEcolesAccueil;

/// <summary>MemeGroupe : même groupe scolaire que l'école courante (dossier transmis sans délai).</summary>
public sealed record EcoleAccueilDto(Guid Id, string Nom, bool MemeGroupe);
