using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Application.Bulletins.Queries.BulletinsExternes;

internal sealed class ScanBulletinExterneHandler(IBulletinRecuRepository recus, IStockageFichiers stockage) : IQueryHandler<ScanBulletinExterneQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(ScanBulletinExterneQuery request, CancellationToken cancellationToken)
    {
        var bulletin = await recus.GetAsync(new BulletinRecuId(request.BulletinId), cancellationToken);
        if (bulletin?.Scan is null || bulletin.Eleve != request.EleveId || await stockage.OuvrirAsync(bulletin.Scan, cancellationToken) is not { } flux)
        {
            return EvaluationErrors.BulletinIntrouvable;
        }

        await using (flux)
        {
            using var copie = new MemoryStream();
            await flux.CopyToAsync(copie, cancellationToken);
            var extension = Path.GetExtension(bulletin.Scan).ToLowerInvariant();
            var type = extension switch { ".png" => "image/png", ".jpg" or ".jpeg" => "image/jpeg", _ => Fichier.Pdf };
            return new Fichier($"bulletin-externe-{bulletin.Id.Value}{(extension.Length > 0 ? extension : ".pdf")}", type, copie.ToArray());
        }
    }
}
