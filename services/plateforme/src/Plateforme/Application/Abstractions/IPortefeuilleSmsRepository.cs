using BuildingBlocks.Domain;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Application.Abstractions;

public interface IPortefeuilleSmsRepository
{
    void Add(PortefeuilleSms portefeuille);

    Task<PortefeuilleSms?> DeLEcoleAsync(EcoleId ecole, CancellationToken cancellationToken);
}
