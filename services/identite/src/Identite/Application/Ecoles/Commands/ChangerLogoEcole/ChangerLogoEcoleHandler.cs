using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;

namespace Identite.Application.Ecoles.Commands.ChangerLogoEcole;

internal sealed class ChangerLogoEcoleHandler(IEcoleRepository ecoles, IStockageFichiers stockage, IUtilisateurCourant courant) : ICommandHandler<ChangerLogoEcoleCommand, Result>
{
    public static string? TypeDe(string nomFichier) => Path.GetExtension(nomFichier).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        _ => null,
    };

    public async Task<Result> Handle(ChangerLogoEcoleCommand request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(courant.RequireEcoleId()), cancellationToken);
        if (ecole is null)
        {
            return Result.Failure(IdentiteErrors.EcoleIntrouvable);
        }

        // Nouvelle clé à chaque logo : les clients la gardent en cache sans risque.
        var extension = Path.GetExtension(request.NomFichier).ToLowerInvariant();
        var cle = await stockage.EnregistrerAsync($"logos/{ecole.Id.Value}/{Guid.CreateVersion7():N}{extension}", request.Logo, TypeDe(request.NomFichier)!, cancellationToken);
        return ecole.ChangerLogo(cle);
    }
}
