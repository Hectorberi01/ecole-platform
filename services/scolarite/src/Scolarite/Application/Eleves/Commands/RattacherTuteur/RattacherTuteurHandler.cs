using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Echanges;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.RattacherTuteur;

internal sealed class RattacherTuteurHandler(IEleveRepository eleves, ITuteurRepository tuteurs, TimeProvider temps)
    : ICommandHandler<RattacherTuteurCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(RattacherTuteurCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return ScolariteErrors.EleveIntrouvable;
        }

        var telephone = Telephone.Depuis(request.Telephone);
        if (telephone.IsFailure)
        {
            return telephone.Error;
        }

        var tuteur = await tuteurs.ParTelephoneAsync(telephone.Value, cancellationToken);
        if (tuteur is null)
        {
            var nouveau = Tuteur.Creer(new EcoleId(eleve.TenantId), request.Nom, request.Prenoms, telephone.Value);
            if (nouveau.IsFailure)
            {
                return nouveau.Error;
            }

            tuteur = nouveau.Value;
            tuteurs.Add(tuteur);
        }

        var rattachement = eleve.RattacherTuteur(tuteur.Id, request.Lien.VersDomaine(), temps);
        return rattachement.IsSuccess ? tuteur.Id.Value : rattachement.Error;
    }
}
