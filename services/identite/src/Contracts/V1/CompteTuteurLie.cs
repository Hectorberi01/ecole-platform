namespace Identite.Contracts.V1;

/// <summary>Topic utilisateur : le tuteur (Scolarite) a un compte parent ; il voit les fiches de ses enfants.</summary>
public sealed record CompteTuteurLie(Guid TuteurId, Guid UtilisateurId, Guid EcoleId, DateTimeOffset LieLe);
