using Finance.Application.Echanges;

namespace Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;

public sealed record FraisSaisi(TypeFraisDto Type, string Libelle, long Montant, int NombreEcheances, bool Obligatoire = true);
