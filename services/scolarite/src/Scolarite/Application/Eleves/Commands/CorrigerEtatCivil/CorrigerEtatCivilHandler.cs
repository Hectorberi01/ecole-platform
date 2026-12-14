using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Echanges;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Commands.CorrigerEtatCivil;

internal sealed class CorrigerEtatCivilHandler(IEleveRepository eleves, TimeProvider temps) : ICommandHandler<CorrigerEtatCivilCommand, Result>
{
    public async Task<Result> Handle(CorrigerEtatCivilCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        if (eleve is null)
        {
            return Result.Failure(ScolariteErrors.EleveIntrouvable);
        }

        var etatCivil = EtatCivil.Creer(request.Nom, request.Prenoms, request.Sexe.VersDomaine(), request.DateNaissance, request.LieuNaissance);
        return etatCivil.IsFailure ? Result.Failure(etatCivil.Error) : eleve.CorrigerEtatCivil(etatCivil.Value, temps);
    }
}
