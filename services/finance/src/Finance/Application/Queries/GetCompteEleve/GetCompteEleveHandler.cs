using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;

namespace Finance.Application.Queries.GetCompteEleve;

internal sealed class GetCompteEleveHandler(ICompteEleveRepository comptes) : IQueryHandler<GetCompteEleveQuery, Result<CompteEleveDto>>
{
    public async Task<Result<CompteEleveDto>> Handle(GetCompteEleveQuery request, CancellationToken cancellationToken)
    {
        var compte = await comptes.GetByEleveAsync(request.EleveId, cancellationToken);
        if (compte is null)
        {
            return Error.NotFound("compte-eleve.introuvable", "Compte élève introuvable.");
        }

        return new CompteEleveDto(
            compte.Id, compte.EleveId, compte.Matricule,
            new MontantDto(compte.Solde.Amount, compte.Solde.Currency), compte.OuvertLe);
    }
}
