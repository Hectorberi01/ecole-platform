using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.Autorisations.Commands.AttribuerRolePoste;
using Identite.Domain.Comptes;

namespace Identite.Application.Autorisations.Commands.RetirerRolesPoste;

internal sealed class RetirerRolesPosteHandler(IUtilisateurRepository utilisateurs, TimeProvider temps) : ICommandHandler<RetirerRolesPosteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RetirerRolesPosteCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        if (utilisateur is null)
        {
            return 0;
        }

        var ecole = new EcoleId(request.EcoleId);
        var aRetirer = utilisateur.Attributions
            .Where(a => a.EstEnVigueur && a.Portee.Ecole == ecole && AttribuerRolePosteHandler.RolesDePoste.Contains(a.Role))
            .Select(a => a.Id)
            .ToList();
        foreach (var attribution in aRetirer)
        {
            var retrait = utilisateur.RetirerRole(attribution, temps);
            if (retrait.IsFailure)
            {
                return retrait.Error;
            }
        }

        return aRetirer.Count;
    }
}
