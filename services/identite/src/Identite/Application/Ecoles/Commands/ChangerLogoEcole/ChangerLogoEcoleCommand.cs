using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Commands.ChangerLogoEcole;

/// <summary>Logo de l'école courante (PNG ou JPG, 1 Mo au plus), rangé dans le stockage de fichiers.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ChangerLogoEcoleCommand(Stream Logo, string NomFichier) : ICommand<Result>;
