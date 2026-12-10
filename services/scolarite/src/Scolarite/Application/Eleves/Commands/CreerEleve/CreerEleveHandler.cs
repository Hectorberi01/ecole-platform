using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Scolarite.Application.Echanges;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.CreerEleve;

internal sealed class CreerEleveHandler(CreationEleve creation, IUtilisateurCourant courant) : ICommandHandler<CreerEleveCommand, Result<EleveCreeDto>>
{
    public async Task<Result<EleveCreeDto>> Handle(CreerEleveCommand request, CancellationToken cancellationToken)
    {
        var etatCivil = EtatCivil.Creer(request.Nom, request.Prenoms, request.Sexe.VersDomaine(), request.DateNaissance, request.LieuNaissance);
        if (etatCivil.IsFailure)
        {
            return etatCivil.Error;
        }

        Telephone? telephone = null;
        if (!string.IsNullOrWhiteSpace(request.TelephoneTuteur))
        {
            var saisi = Telephone.Depuis(request.TelephoneTuteur);
            if (saisi.IsFailure)
            {
                return saisi.Error;
            }

            telephone = saisi.Value;
        }

        return await creation.CreerAsync(new EcoleId(courant.RequireEcoleId()), etatCivil.Value, telephone, null, cancellationToken);
    }
}
