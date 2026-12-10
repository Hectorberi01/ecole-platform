using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Application.CreditsSms.Commands.AcheterPackSms;

internal sealed class AcheterPackSmsHandler(IPortefeuilleSmsRepository portefeuilles, IEcoleClienteRepository ecoles, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<AcheterPackSmsCommand, Result>
{
    public async Task<Result> Handle(AcheterPackSmsCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(courant.RequireEcoleId());
        var portefeuille = await portefeuilles.DeLEcoleAsync(ecole, cancellationToken);
        if (portefeuille is null)
        {
            if (await ecoles.GetAsync(ecole, cancellationToken) is null)
            {
                return Result.Failure(PlateformeErrors.EcoleIntrouvable);
            }

            portefeuille = PortefeuilleSms.Ouvrir(ecole, SeuilAlerte.ParDefaut);
            portefeuilles.Add(portefeuille);
        }

        return portefeuille.Acheter(request.Credits, Money.FromXof(request.Prix), temps);
    }
}
