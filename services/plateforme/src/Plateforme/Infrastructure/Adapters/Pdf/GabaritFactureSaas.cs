using System.Text.Json;
using BuildingBlocks.Adapters.Pdf;
using Plateforme.Application.FacturationSaas.Queries.TelechargerFactureSaas;
using QuestPDF.Infrastructure;

namespace Plateforme.Infrastructure.Adapters.Pdf;

/// <summary>Facture de l'abonnement SaaS d'une école.</summary>
internal sealed class GabaritFactureSaas : IGabaritPdf
{
    public string Nom => TelechargerFactureSaasQuery.Gabarit;

    public void Composer(IDocumentContainer document, JsonElement modele) =>
        document.PageA4($"Facture {modele.Texte("Numero")}", page =>
        {
            page.Spacing(4);
            page.Champ("Émise le", Date(modele, "EmiseLe"));
            page.Champ("Échéance", Date(modele, "Echeance"));
            page.Tableau(
                ["Libellé", "Quantité", "Prix unitaire", "Total"],
                modele.Liste("Lignes").Select(l => (IReadOnlyList<string>)[l.Texte("Libelle"), l.Texte("Quantite"), l.Montant("PrixUnitaire"), l.Montant("Total")]));
            page.Champ("Total", modele.Montant("Total"));
            page.Champ("Payé", modele.Montant("Paye"));
            page.Champ("Reste dû", modele.Montant("ResteDu"));
        });

    private static string Date(JsonElement modele, string propriete) =>
        modele.TryGetProperty(propriete, out var valeur) && valeur.TryGetDateTimeOffset(out var date)
            ? date.ToString("d MMMM yyyy", MiseEnPage.Francais)
            : modele.Texte(propriete);
}
