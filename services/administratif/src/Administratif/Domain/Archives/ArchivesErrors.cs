using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Archives;

public static class ArchivesErrors
{
    public static readonly Error DureeInvalide = Error.Validation("archive.duree-invalide", "La durée de conservation va de 1 à 100 ans.");

    public static readonly Error ElementInvalide = Error.Validation("archive.element-invalide", "Un élément archivé a une référence et un libellé.");
}
