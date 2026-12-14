using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.ReactiverCompte;

internal sealed class ReactiverCompteHandler(IUtilisateurRepository utilisateurs, IUtilisateurCourant courant) : ICommandHandler<ReactiverCompteCommand, Result>
{
    public async Task<Result> Handle(ReactiverCompteCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        var gere = CompteGere.Verifier(utilisateur, courant);
        return gere.IsFailure ? gere : utilisateur!.Reactiver();
    }
}
