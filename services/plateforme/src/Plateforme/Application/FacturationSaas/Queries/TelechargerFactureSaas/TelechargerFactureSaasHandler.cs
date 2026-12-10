using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.FacturationSaas.Queries.TelechargerFactureSaas;

internal sealed class TelechargerFactureSaasHandler(IFactureSaasRepository factures, IGenerateurPdf pdf, IUtilisateurCourant courant)
    : IQueryHandler<TelechargerFactureSaasQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(TelechargerFactureSaasQuery request, CancellationToken cancellationToken)
    {
        var facture = await factures.GetAsync(new FactureSaasId(request.FactureId), cancellationToken);
        if (facture is null || facture.Ecole.Value != courant.RequireEcoleId() || facture.Statut == StatutFactureSaas.Brouillon)
        {
            return PlateformeErrors.FactureIntrouvable;
        }

        var modele = new
        {
            Numero = facture.Numero.Valeur,
            facture.EmiseLe,
            facture.Echeance,
            Lignes = facture.Lignes.Select(l => new { l.Libelle, l.Quantite, PrixUnitaire = l.PrixUnitaire.Amount, Total = l.Total.Amount }).ToList(),
            Total = facture.Total.Amount,
            Paye = facture.Paye.Amount,
            ResteDu = facture.ResteDu.Amount,
        };
        var contenu = await pdf.GenererAsync(TelechargerFactureSaasQuery.Gabarit, modele, cancellationToken);
        return new Fichier($"{facture.Numero.Valeur}.pdf", Fichier.Pdf, contenu);
    }
}
