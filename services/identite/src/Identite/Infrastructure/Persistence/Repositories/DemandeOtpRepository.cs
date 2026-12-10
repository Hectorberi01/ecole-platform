using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Identite.Infrastructure.Persistence.Repositories;

internal sealed class DemandeOtpRepository(IdentiteDbContext db) : IDemandeOtpRepository
{
    public void Add(DemandeOtp demande) => db.Set<DemandeOtp>().Add(demande);

    public Task<DemandeOtp?> GetAsync(DemandeOtpId id, CancellationToken cancellationToken) => db.Set<DemandeOtp>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<int> CompterDepuisAsync(Telephone telephone, DateTimeOffset depuis, CancellationToken cancellationToken) =>
        db.Set<DemandeOtp>().CountAsync(d => d.Telephone == telephone && d.DemandeeLe >= depuis, cancellationToken);

    public Task<DemandeOtp?> DerniereAsync(Telephone telephone, CancellationToken cancellationToken) =>
        db.Set<DemandeOtp>().Where(d => d.Telephone == telephone).OrderByDescending(d => d.DemandeeLe).FirstOrDefaultAsync(cancellationToken);
}
