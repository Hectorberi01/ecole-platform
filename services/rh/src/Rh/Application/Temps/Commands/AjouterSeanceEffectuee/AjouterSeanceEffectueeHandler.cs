using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Application.Temps.Commands.AjouterSeanceEffectuee;

internal sealed class AjouterSeanceEffectueeHandler(IEmployeRepository employes, IFeuilleDHeuresRepository feuilles)
    : ICommandHandler<AjouterSeanceEffectueeCommand, Result>
{
    public async Task<Result> Handle(AjouterSeanceEffectueeCommand request, CancellationToken cancellationToken)
    {
        var employe = await employes.GetAsync(new EmployeId(request.EmployeId), cancellationToken);
        var mois = MoisPaie.Depuis(request.Date.Year, request.Date.Month);
        var duree = HeuresEffectuees.Depuis(request.Minutes);
        if (employe is null || mois.IsFailure || duree.IsFailure)
        {
            return Result.Failure(employe is null ? RhErrors.EmployeIntrouvable : mois.IsFailure ? mois.Error : duree.Error);
        }

        var feuille = await feuilles.PourAsync(employe.Id, mois.Value, cancellationToken);
        if (feuille is null)
        {
            feuille = FeuilleDHeures.Ouvrir(new EcoleId(employe.TenantId), employe.Id, mois.Value);
            feuilles.Add(feuille);
        }

        var ajout = feuille.AjouterSeance(request.SeanceId, request.Date, request.ClasseId, duree.Value);
        return ajout.IsFailure && ajout.Error == TempsErrors.SeanceDejaComptee ? Result.Success() : ajout;
    }
}
