using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.CreerCompteEleve;

internal sealed class CreerCompteEleveHandler(IUtilisateurRepository utilisateurs, IEcoleRepository ecoles, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<CreerCompteEleveCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreerCompteEleveCommand request, CancellationToken cancellationToken)
    {
        if (courant.EcoleId is not { } ecoleId || await ecoles.GetAsync(new EcoleId(ecoleId), cancellationToken) is null)
        {
            return IdentiteErrors.EcoleIntrouvable;
        }

        var telephone = Telephone.Depuis(request.Telephone);
        var nom = NomAffiche.Depuis(request.Nom);
        if (telephone.IsFailure || nom.IsFailure)
        {
            return telephone.IsFailure ? telephone.Error : nom.Error;
        }

        var utilisateur = await utilisateurs.ParTelephoneAsync(telephone.Value, cancellationToken);
        if (utilisateur is null)
        {
            utilisateur = Utilisateur.CreerAvecTelephone(nom.Value, telephone.Value, temps);
            utilisateurs.Add(utilisateur);
        }

        var lien = utilisateur.LierEleve(new EcoleId(ecoleId), request.EleveId, request.ClasseId, temps);
        return lien.IsSuccess ? utilisateur.Id.Value : lien.Error;
    }
}
