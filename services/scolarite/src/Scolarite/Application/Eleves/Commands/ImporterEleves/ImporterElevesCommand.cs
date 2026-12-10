using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.ImporterEleves;

/// <summary>
/// Import Excel déjà déposé (clé de stockage). Colonnes : Nom, Prenoms, Sexe (M/F), DateNaissance (jj/mm/aaaa), LieuNaissance, TelephoneTuteur.
/// Les lignes valides sont créées ; le rapport liste les lignes en erreur.
/// </summary>
[Autoriser(Roles.Secretaire)]
public sealed record ImporterElevesCommand(Stream Contenu) : ICommand<Result<RapportImport>>;
