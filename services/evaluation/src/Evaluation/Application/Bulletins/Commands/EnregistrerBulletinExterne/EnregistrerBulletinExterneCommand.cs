using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.EnregistrerBulletinExterne;

/// <summary>Bulletin papier d'une école hors plateforme, recopié avec son scan (PDF, JPG ou PNG).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire)]
public sealed record EnregistrerBulletinExterneCommand(
    Guid EleveId,
    string Ecole,
    string Annee,
    string Periode,
    string Classe,
    decimal Moyenne,
    int? Rang,
    int? Effectif,
    string? Appreciation,
    Stream Scan,
    string NomScan) : ICommand<Result<Guid>>;
