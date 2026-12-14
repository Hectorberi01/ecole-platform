using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.Ecoles.Commands.ChangerLogoEcole;

namespace Identite.Application.Ecoles.Queries.LogoEcole;

internal sealed class LogoEcoleHandler(IEcoleRepository ecoles, IStockageFichiers stockage, IUtilisateurCourant courant) : IQueryHandler<LogoEcoleQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(LogoEcoleQuery request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(courant.RequireEcoleId()), cancellationToken);
        if (ecole?.Parametres.Logo is not { } cle || await stockage.OuvrirAsync(cle, cancellationToken) is not { } flux)
        {
            return IdentiteErrors.LogoIntrouvable;
        }

        await using (flux)
        {
            using var copie = new MemoryStream();
            await flux.CopyToAsync(copie, cancellationToken);
            return new Fichier($"logo{Path.GetExtension(cle)}", ChangerLogoEcoleHandler.TypeDe(cle) ?? "image/png", copie.ToArray());
        }
    }
}
