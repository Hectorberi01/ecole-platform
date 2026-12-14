using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.DetacherTuteur;

internal sealed class DetacherTuteurHandler(IEleveRepository eleves, TimeProvider temps) : ICommandHandler<DetacherTuteurCommand, Result>
{
    public async Task<Result> Handle(DetacherTuteurCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        // Le contact principal qui part passe la main au premier tuteur restant.
        var tuteur = new TuteurId(request.TuteurId);
        if (eleve.Tuteurs.SingleOrDefault(t => t.Id == tuteur) is { EstContactPrincipal: true } && eleve.Tuteurs.FirstOrDefault(t => t.Id != tuteur) is { } suivant)
        {
            var designation = eleve.DesignerContactPrincipal(suivant.Id);
            if (designation.IsFailure)
            {
                return designation;
            }
        }

        return eleve.DetacherTuteur(tuteur, temps);
    }
}
