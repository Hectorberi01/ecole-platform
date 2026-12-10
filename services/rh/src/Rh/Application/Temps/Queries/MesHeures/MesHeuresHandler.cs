using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;

namespace Rh.Application.Temps.Queries.MesHeures;

internal sealed class MesHeuresHandler(IEmployeRepository employes, ILecteurRh lecteur, IUtilisateurCourant courant)
    : IQueryHandler<MesHeuresQuery, Result<HeuresDuMoisDto>>
{
    public async Task<Result<HeuresDuMoisDto>> Handle(MesHeuresQuery request, CancellationToken cancellationToken)
    {
        var employe = await employes.DuCompteAsync(courant.RequireId(), cancellationToken);
        if (employe is null)
        {
            return RhErrors.PasDeCompte;
        }

        return await lecteur.HeuresAsync(employe.Id.Value, request.Annee, request.Mois, cancellationToken)
            ?? new HeuresDuMoisDto(request.Annee, request.Mois, "Vide", 0, []);
    }
}
