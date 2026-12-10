using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Reporting.Application.Exports.Commands.PlanifierExport;

/// <summary>Export produit puis stocké ; renvoie la clé du fichier (téléchargement par l'Api).</summary>
[Autoriser(Roles.Directeur, Roles.Comptable, Roles.Fondateur, Systeme = true)]
public sealed record PlanifierExportCommand(TypeExport Type, FormatExport Format = FormatExport.Excel) : ICommand<Result<Guid>>
{
    public const string GabaritPdf = "reporting/export";
}
