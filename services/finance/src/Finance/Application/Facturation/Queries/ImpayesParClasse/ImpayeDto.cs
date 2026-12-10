namespace Finance.Application.Facturation.Queries.ImpayesParClasse;

public sealed record ImpayeDto(Guid ClasseId, string Classe, Guid EleveId, string Eleve, long EnRetard, DateOnly PlusAncienneEcheance);
