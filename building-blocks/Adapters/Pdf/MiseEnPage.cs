using System.Globalization;
using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BuildingBlocks.Adapters.Pdf;

/// <summary>Page A4 commune (titre, pied de page numéroté) et lecture du modèle JSON.</summary>
public static class MiseEnPage
{
    public static readonly CultureInfo Francais = CultureInfo.GetCultureInfo("fr-FR");

    public static void PageA4(this IDocumentContainer document, string titre, Action<ColumnDescriptor> contenu)
    {
        ArgumentNullException.ThrowIfNull(document);
        document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1.5f, Unit.Centimetre);
            page.DefaultTextStyle(t => t.FontSize(10));
            page.Header().PaddingBottom(10).Text(titre).FontSize(16).SemiBold();
            page.Content().Column(contenu);
            page.Footer().AlignCenter().Text(t =>
            {
                t.CurrentPageNumber();
                t.Span(" / ");
                t.TotalPages();
            });
        });
    }

    /// <summary>Tableau : une ligne d'en-tête puis les lignes, colonnes de même largeur.</summary>
    public static void Tableau(this ColumnDescriptor colonne, IReadOnlyList<string> entetes, IEnumerable<IReadOnlyList<string>> lignes)
    {
        ArgumentNullException.ThrowIfNull(colonne);
        ArgumentNullException.ThrowIfNull(entetes);
        colonne.Item().PaddingVertical(5).Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                foreach (var _ in entetes)
                {
                    c.RelativeColumn();
                }
            });
            foreach (var entete in entetes)
            {
                table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(entete).SemiBold();
            }

            foreach (var ligne in lignes)
            {
                foreach (var cellule in ligne)
                {
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(cellule);
                }
            }
        });
    }

    public static void Champ(this ColumnDescriptor colonne, string libelle, string? valeur)
    {
        ArgumentNullException.ThrowIfNull(colonne);
        colonne.Item().Text(t =>
        {
            t.Span($"{libelle} : ").SemiBold();
            t.Span(valeur ?? "—");
        });
    }

    public static string Texte(this JsonElement modele, string propriete) =>
        modele.TryGetProperty(propriete, out var valeur) ? Texte(valeur) : "";

    public static string Texte(this JsonElement valeur) => valeur.ValueKind switch
    {
        JsonValueKind.String => valeur.GetString() ?? "",
        JsonValueKind.Number => valeur.GetDecimal() is var nombre && nombre == decimal.Truncate(nombre) ? nombre.ToString("N0", Francais) : valeur.GetDecimal().ToString("0.##", Francais),
        JsonValueKind.True => "oui",
        JsonValueKind.False => "non",
        JsonValueKind.Null or JsonValueKind.Undefined => "",
        _ => valeur.GetRawText(),
    };

    /// <summary>Montant entier en francs CFA (XOF), espaces des milliers.</summary>
    public static string Montant(this JsonElement modele, string propriete) =>
        modele.TryGetProperty(propriete, out var valeur) && valeur.ValueKind == JsonValueKind.Number
            ? string.Create(Francais, $"{valeur.GetDecimal():N0} FCFA")
            : "";

    public static IEnumerable<JsonElement> Liste(this JsonElement modele, string propriete) =>
        modele.TryGetProperty(propriete, out var valeur) && valeur.ValueKind == JsonValueKind.Array ? valeur.EnumerateArray() : [];
}
