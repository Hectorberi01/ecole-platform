using BuildingBlocks.Domain.Results;

namespace Reporting.Application;

public static class ReportingErrors
{
    public static readonly Error EcoleHorsGroupe = Error.Forbidden("tableau.ecole-hors-groupe", "Ces écoles ne sont pas toutes dans votre groupe scolaire.");
    public static readonly Error ReconstructionIntrouvable = Error.NotFound("reconstruction.introuvable", "Reconstruction introuvable.");
    public static readonly Error ExportIntrouvable = Error.NotFound("export.introuvable", "Export introuvable.");
}
