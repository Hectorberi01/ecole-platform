using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.DesignerContactPrincipal;

internal sealed class DesignerContactPrincipalHandler(IEleveRepository eleves) : ICommandHandler<DesignerContactPrincipalCommand, Result>
{
    public async Task<Result> Handle(DesignerContactPrincipalCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        return eleve is null ? Result.Failure(ScolariteErrors.EleveIntrouvable) : eleve.DesignerContactPrincipal(new TuteurId(request.TuteurId));
    }
}
