using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using VieScolaire.Application.Abstractions;
using VieScolaire.Application.Echanges;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Application.Discipline.Commands.ProposerSanction;

internal sealed class ProposerSanctionHandler(IIncidentRepository incidents, ISanctionRepository sanctions, IUtilisateurCourant courant) : ICommandHandler<ProposerSanctionCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(ProposerSanctionCommand request, CancellationToken cancellationToken)
    {
        Incident? incident = null;
        if (request.IncidentId is { } id && (incident = await incidents.GetAsync(new IncidentId(id), cancellationToken)) is null)
        {
            return VieScolaireErrors.IncidentIntrouvable;
        }

        DureeSanction? duree = null;
        if (request.Duree is { } d)
        {
            var lue = DureeSanction.Depuis(d);
            if (lue.IsFailure)
            {
                return lue.Error;
            }

            duree = lue.Value;
        }

        var sanction = Sanction.Proposer(new EcoleId(courant.RequireEcoleId()), request.EleveId, incident, request.Type.VersDomaine(), duree, request.Debut, courant.RequireId());
        if (sanction.IsFailure)
        {
            return sanction.Error;
        }

        sanctions.Add(sanction.Value);
        return sanction.Value.Id.Value;
    }
}
