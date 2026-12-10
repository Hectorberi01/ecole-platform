using Administratif.Application.Abstractions;
using Administratif.Application.Echanges;
using Administratif.Domain.Archives;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;

namespace Administratif.Application.Archives.Commands.ArchiverElement;

internal sealed class ArchiverElementHandler(IArchiveRepository archives, TimeProvider temps) : ICommandHandler<ArchiverElementCommand, Result>
{
    public async Task<Result> Handle(ArchiverElementCommand request, CancellationToken cancellationToken)
    {
        var dossier = await archives.DeLEleveAsync(request.EleveId, cancellationToken);
        if (dossier is null)
        {
            dossier = DossierArchive.Ouvrir(new EcoleId(request.EcoleId), request.EleveId, DureeConservation.Depuis(ArchiverElementCommand.ConservationAnnees).Value);
            archives.Add(dossier);
        }

        return dossier.Archiver(request.Nature.VersDomaine(), request.Reference, request.Libelle, request.Date, null, temps);
    }
}
