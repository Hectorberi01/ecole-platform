using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Application.Discipline.Commands.ValiderSanction;

internal sealed class ValiderSanctionHandler(ISanctionRepository sanctions, IUtilisateurCourant courant, TimeProvider temps) : ICommandHandler<ValiderSanctionCommand, Result>
{
    public async Task<Result> Handle(ValiderSanctionCommand request, CancellationToken cancellationToken)
    {
        var sanction = await sanctions.GetAsync(new SanctionId(request.SanctionId), cancellationToken);
        if (sanction is null)
        {
            return Result.Failure(VieScolaireErrors.SanctionIntrouvable);
        }

        return request.Validee ? sanction.Valider(courant.RequireId(), temps) : sanction.Annuler(request.MotifRefus ?? string.Empty);
    }
}
