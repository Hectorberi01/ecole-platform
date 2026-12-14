using Finance.Application.Echanges;

namespace Finance.Application.Encaissement.Queries.MoyensPaiement;

public sealed record MoyenPaiementDto(OperateurDto Operateur, bool OuvertParents, bool OuvertCaisse, decimal TauxFrais, bool FraisAuParent);
