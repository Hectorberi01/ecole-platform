namespace Identite.Contracts.V1;

/// <summary>Topic ecole : TypePeriode = Trimestre ou Semestre. GroupeScolaireId nul pour une école isolée.</summary>
public sealed record EcoleCreee(Guid EcoleId, Guid? GroupeScolaireId, string Nom, string TypePeriode, DateTimeOffset CreeeLe);
