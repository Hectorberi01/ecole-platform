using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Rh.Application.Abstractions;
using Rh.Application.Echanges;
using Rh.Domain.Contrats;
using Rh.Domain.Personnel;

namespace Rh.Application.Contrats.Commands.SignerContrat;

internal sealed class SignerContratHandler(IEmployeRepository employes, IContratRepository contrats, TimeProvider temps)
    : ICommandHandler<SignerContratCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(SignerContratCommand request, CancellationToken cancellationToken)
    {
        var employe = await employes.GetAsync(new EmployeId(request.EmployeId), cancellationToken);
        if (employe is null)
        {
            return RhErrors.EmployeIntrouvable;
        }

        var periode = PeriodeContrat.Depuis(request.Debut, request.Fin);
        if (periode.IsFailure)
        {
            return periode.Error;
        }

        SalaireMensuel? salaire = null;
        TauxHoraire? taux = null;
        if (request.SalaireMensuel is { } s)
        {
            var lu = SalaireMensuel.Depuis(Money.FromXof(s));
            if (lu.IsFailure)
            {
                return lu.Error;
            }

            salaire = lu.Value;
        }

        if (request.TauxHoraire is { } t)
        {
            var lu = TauxHoraire.Depuis(Money.FromXof(t));
            if (lu.IsFailure)
            {
                return lu.Error;
            }

            taux = lu.Value;
        }

        var enCours = await contrats.EnCoursAsync(employe.Id, cancellationToken) is not null;
        var contrat = Contrat.Signer(employe, request.Type.VersDomaine(), periode.Value, salaire, taux, enCours, temps);
        if (contrat.IsFailure)
        {
            return contrat.Error;
        }

        contrats.Add(contrat.Value);
        return contrat.Value.Id.Value;
    }
}
