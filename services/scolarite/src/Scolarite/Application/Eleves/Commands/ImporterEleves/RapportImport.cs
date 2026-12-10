namespace Scolarite.Application.Eleves.Commands.ImporterEleves;

public sealed record RapportImport(Guid Id, int Crees, IReadOnlyList<EleveCreeDto> Eleves, IReadOnlyList<LigneEnErreur> Erreurs);
