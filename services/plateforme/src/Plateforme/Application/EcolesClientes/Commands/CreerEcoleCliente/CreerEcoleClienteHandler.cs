using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Application.EcolesClientes.Commands.CreerEcoleCliente;

internal sealed class CreerEcoleClienteHandler(IEcoleClienteRepository ecoles, TimeProvider temps) : ICommandHandler<CreerEcoleClienteCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(CreerEcoleClienteCommand request, CancellationToken cancellationToken)
    {
        var ville = Ville.Depuis(request.Ville, request.Pays);
        if (ville.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(ville.Error));
        }

        var ecole = EcoleCliente.Creer(request.Nom, ville.Value, request.NomContact, request.FonctionContact, request.TelephoneContact, temps);
        if (ecole.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(ecole.Error));
        }

        if (request.GroupeScolaireId is { } groupe)
        {
            ecole.Value.RattacherAuGroupe(groupe);
        }

        ecoles.Add(ecole.Value);
        return Task.FromResult(Result.Success(ecole.Value.Id.Value));
    }
}
