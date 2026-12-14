using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Commands.ChangerPhotoEleve;

internal sealed class ChangerPhotoEleveHandler(IEleveRepository eleves, IStockageFichiers stockage) : ICommandHandler<ChangerPhotoEleveCommand, Result>
{
    public static string? TypeDe(string nomFichier) => Path.GetExtension(nomFichier).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        _ => null,
    };

    public async Task<Result> Handle(ChangerPhotoEleveCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        // Nouvelle clé à chaque photo : les clients la gardent en cache sans risque.
        var extension = Path.GetExtension(request.NomFichier).ToLowerInvariant();
        var cle = await stockage.EnregistrerAsync($"photos/{eleve.TenantId}/{eleve.Id.Value}/{Guid.CreateVersion7():N}{extension}", request.Photo, TypeDe(request.NomFichier)!, cancellationToken);
        var photo = PhotoRef.Depuis(cle);
        if (photo.IsFailure)
        {
            return Result.Failure(photo.Error);
        }

        eleve.ChangerPhoto(photo.Value);
        return Result.Success();
    }
}
