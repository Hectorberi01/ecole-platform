using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Personnel;

namespace Rh.Application.Personnel.Commands.EnregistrerSortie;

internal sealed class EnregistrerSortieHandler(IEmployeRepository employes, TimeProvider temps) : ICommandHandler<EnregistrerSortieCommand, Result>
{
    public async Task<Result> Handle(EnregistrerSortieCommand request, CancellationToken cancellationToken)
    {
        var employe = await employes.GetAsync(new EmployeId(request.EmployeId), cancellationToken);
        return employe is null ? Result.Failure(RhErrors.EmployeIntrouvable) : employe.Sortir(request.DateSortie, temps);
    }
}
