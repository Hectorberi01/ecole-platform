using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Domain.Modeles;

namespace Communication.Application.Modeles.Commands.ModifierModeleMessage;

internal sealed class ModifierModeleMessageHandler(IModeleMessageRepository modeles, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<ModifierModeleMessageCommand, Result>
{
    public async Task<Result> Handle(ModifierModeleMessageCommand request, CancellationToken cancellationToken)
    {
        var contenu = ContenuModele.Depuis(request.Contenu);
        if (contenu.IsFailure)
        {
            return Result.Failure(contenu.Error);
        }

        var modele = await modeles.PourAsync(request.Evenement.VersDomaine(), request.Langue.VersDomaine(), cancellationToken);
        if (modele is null)
        {
            modeles.Add(ModeleMessage.Creer(new EcoleId(courant.RequireEcoleId()), request.Evenement.VersDomaine(), request.Langue.VersDomaine(), contenu.Value));
        }
        else
        {
            modele.Modifier(contenu.Value, temps);
        }

        return Result.Success();
    }
}
