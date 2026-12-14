using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Application.Bulletins.Commands.EnregistrerBulletinExterne;

internal sealed class EnregistrerBulletinExterneHandler(IBulletinRecuRepository recus, IStockageFichiers stockage, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EnregistrerBulletinExterneCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(EnregistrerBulletinExterneCommand request, CancellationToken cancellationToken)
    {
        var ecole = courant.RequireEcoleId();
        var existants = await recus.DeLEleveAsync(request.EleveId, cancellationToken);
        if (existants.Any(b => b.Annee == request.Annee.Trim() && string.Equals(b.Periode, request.Periode.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return BulletinsExternesErrors.DejaEnregistre;
        }

        var extension = Path.GetExtension(request.NomScan).ToLowerInvariant();
        var type = extension == ".pdf" ? Fichier.Pdf : extension == ".png" ? "image/png" : "image/jpeg";
        var scan = await stockage.EnregistrerAsync($"bulletins-externes/{ecole}/{request.EleveId}/{Guid.CreateVersion7()}{extension}", request.Scan, type, cancellationToken);
        var saisie = new BulletinRecu.Saisie(request.Ecole, request.Annee, request.Periode, request.Classe, request.Moyenne, request.Rang, request.Effectif, request.Appreciation, scan);
        var bulletin = BulletinRecu.Saisir(new EcoleId(ecole), request.EleveId, saisie, courant.Id, temps);
        if (bulletin.IsFailure)
        {
            return bulletin.Error;
        }

        recus.Add(bulletin.Value);
        return bulletin.Value.Id.Value;
    }
}
