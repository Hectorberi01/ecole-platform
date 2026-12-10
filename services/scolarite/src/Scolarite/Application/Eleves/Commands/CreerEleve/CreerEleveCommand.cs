using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Echanges;

namespace Scolarite.Application.Eleves.Commands.CreerEleve;

/// <summary>Premier dossier de l'élève dans l'école. Avec le téléphone d'un tuteur, les doublons possibles sont signalés.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record CreerEleveCommand(string Nom, string Prenoms, SexeDto Sexe, DateOnly DateNaissance, string? LieuNaissance = null, string? TelephoneTuteur = null)
    : ICommand<Result<EleveCreeDto>>;
