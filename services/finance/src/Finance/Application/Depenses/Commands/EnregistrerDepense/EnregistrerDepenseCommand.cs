using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Echanges;

namespace Finance.Application.Depenses.Commands.EnregistrerDepense;

/// <summary>Montant en XOF ; Justificatif = clé du fichier stocké. Système : dépense de paie (PaieValidee).</summary>
[Autoriser(Roles.Comptable, Systeme = true)]
public sealed record EnregistrerDepenseCommand(CategorieDepenseDto Categorie, string Libelle, long Montant, DateOnly Date, string? Justificatif = null)
    : ICommand<Result<Guid>>;
