using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.ChangerPhotoEleve;

/// <summary>Photo d'identité de l'élève (JPG ou PNG, 2 Mo au plus), rangée dans le stockage de fichiers.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record ChangerPhotoEleveCommand(Guid EleveId, Stream Photo, string NomFichier) : ICommand<Result>;
