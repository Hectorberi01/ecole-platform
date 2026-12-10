using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Tenants;

namespace Identite.Application.Ecoles.Commands.CreerEcole;

internal sealed class CreerEcoleHandler(IEcoleRepository ecoles, TimeProvider temps) : ICommandHandler<CreerEcoleCommand, Result>
{
    public async Task<Result> Handle(CreerEcoleCommand request, CancellationToken cancellationToken)
    {
        var id = new EcoleId(request.EcoleId);
        if (await ecoles.GetAsync(id, cancellationToken) is not null)
        {
            return Result.Success();
        }

        var nom = NomEcole.Depuis(request.Nom);
        if (nom.IsFailure)
        {
            return Result.Failure(nom.Error);
        }

        var groupe = request.GroupeScolaireId is { } g ? new GroupeScolaireId(g) : (GroupeScolaireId?)null;
        ecoles.Add(Ecole.Creer(id, nom.Value, groupe, ParametresEcole.ParDefaut, temps));
        return Result.Success();
    }
}
