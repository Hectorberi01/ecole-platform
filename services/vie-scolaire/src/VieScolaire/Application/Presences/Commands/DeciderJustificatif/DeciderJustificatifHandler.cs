using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Application.Presences.Commands.DeciderJustificatif;

internal sealed class DeciderJustificatifHandler(IAbsenceRepository absences, TimeProvider temps) : ICommandHandler<DeciderJustificatifCommand, Result>
{
    public async Task<Result> Handle(DeciderJustificatifCommand request, CancellationToken cancellationToken)
    {
        var absence = await absences.GetAsync(new AbsenceId(request.AbsenceId), cancellationToken);
        if (absence is null)
        {
            return Result.Failure(VieScolaireErrors.AbsenceIntrouvable);
        }

        return request.Accepte ? absence.AccepterJustificatif(temps) : absence.RefuserJustificatif(request.MotifRefus ?? string.Empty);
    }
}
