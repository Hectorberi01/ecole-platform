using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves.Commands.ChangerPhotoEleve;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Queries.PhotoEleve;

internal sealed class PhotoEleveHandler(IEleveRepository eleves, IStockageFichiers stockage, AccesParent acces) : IQueryHandler<PhotoEleveQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(PhotoEleveQuery request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve?.Photo is null || (acces.AgitEnParent && !await acces.EstTuteurDeAsync(eleve, cancellationToken))
            || await stockage.OuvrirAsync(eleve.Photo.Cle, cancellationToken) is not { } flux)
        {
            return ScolariteErrors.PhotoIntrouvable;
        }

        await using (flux)
        {
            using var copie = new MemoryStream();
            await flux.CopyToAsync(copie, cancellationToken);
            return new Fichier($"photo-{eleve.Id.Value}{Path.GetExtension(eleve.Photo.Cle)}", ChangerPhotoEleveHandler.TypeDe(eleve.Photo.Cle) ?? "image/jpeg", copie.ToArray());
        }
    }
}
