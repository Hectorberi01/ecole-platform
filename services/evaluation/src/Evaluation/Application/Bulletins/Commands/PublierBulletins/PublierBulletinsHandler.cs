using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;

namespace Evaluation.Application.Bulletins.Commands.PublierBulletins;

/// <summary>Publie les bulletins validés ; chaque PDF est rendu ensuite, un par un, sur BulletinPublie (hors de cette transaction).</summary>
internal sealed class PublierBulletinsHandler(IBulletinRepository bulletins, TimeProvider temps)
    : ICommandHandler<PublierBulletinsCommand, Result<int>>
{
    public static string Cle(Bulletin bulletin)
    {
        ArgumentNullException.ThrowIfNull(bulletin);
        return $"bulletins/{bulletin.TenantId}/{bulletin.Periode}/{bulletin.Eleve}.pdf";
    }

    public async Task<Result<int>> Handle(PublierBulletinsCommand request, CancellationToken cancellationToken)
    {
        var valides = (await bulletins.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken)).Where(b => b.Statut == StatutBulletin.Valide).ToList();
        foreach (var bulletin in valides)
        {
            var publication = bulletin.Publier(Cle(bulletin), temps);
            if (publication.IsFailure)
            {
                return publication.Error;
            }
        }

        return valides.Count;
    }
}
