namespace Finance.Application.Queries.GetCompteEleve;

public sealed record CompteEleveDto(Guid Id, Guid EleveId, string Matricule, MontantDto Solde, DateTimeOffset OuvertLe);
