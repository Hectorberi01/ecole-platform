using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Depenses;

namespace Finance.Application.Depenses.Commands.EnregistrerDepense;

internal sealed class EnregistrerDepenseHandler(IDepenseRepository depenses, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EnregistrerDepenseCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(EnregistrerDepenseCommand request, CancellationToken cancellationToken)
    {
        Justificatif? justificatif = null;
        if (request.Justificatif is not null)
        {
            var lu = Justificatif.Depuis(request.Justificatif);
            if (lu.IsFailure)
            {
                return Task.FromResult(Result.Failure<Guid>(lu.Error));
            }

            justificatif = lu.Value;
        }

        var depense = Depense.Enregistrer(
            new EcoleId(courant.RequireEcoleId()), request.Categorie.VersDomaine(), request.Libelle, Money.FromXof(request.Montant), request.Date, null, justificatif, temps);
        if (depense.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(depense.Error));
        }

        depenses.Add(depense.Value);
        return Task.FromResult(Result.Success(depense.Value.Id.Value));
    }
}
