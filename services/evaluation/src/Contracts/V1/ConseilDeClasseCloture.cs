namespace Evaluation.Contracts.V1;

/// <summary>Topic conseil-de-classe.</summary>
public sealed record ConseilDeClasseCloture(Guid ConseilId, Guid ClasseId, Guid PeriodeId, int NombreDecisions, DateTimeOffset ClotureLe);
