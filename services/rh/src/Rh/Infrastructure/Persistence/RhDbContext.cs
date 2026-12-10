using BuildingBlocks.Domain;
using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Rh.Domain.Contrats;
using Rh.Domain.Paie;
using Rh.Infrastructure.Securite;

namespace Rh.Infrastructure.Persistence;

/// <summary>Base rh_db : agrégats du service, outbox et inbox. Les montants salariaux sont chiffrés (text).</summary>
public sealed class RhDbContext(DbContextOptions<RhDbContext> options, ITenantContext tenantContext, ChiffrementMontants chiffrement)
    : EcoleDbContext(options, tenantContext)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var montant = new ValueConverter<Money, string>(m => chiffrement.Chiffrer(m), v => chiffrement.Dechiffrer(v));
        modelBuilder.Entity<Contrat>().Property(c => c.Salaire).HasConversion(new ValueConverter<SalaireMensuel?, string?>(
            s => s == null ? null : chiffrement.Chiffrer(s.Montant), v => v == null ? null : SalaireMensuel.Depuis(chiffrement.Dechiffrer(v)).Value));
        modelBuilder.Entity<Contrat>().Property(c => c.Taux).HasColumnName("taux_horaire").HasConversion(new ValueConverter<TauxHoraire?, string?>(
            t => t == null ? null : chiffrement.Chiffrer(t.Montant), v => v == null ? null : TauxHoraire.Depuis(chiffrement.Dechiffrer(v)).Value));
        modelBuilder.Entity<BulletinDePaie>().Property(b => b.SalaireBase).HasConversion(montant);
        modelBuilder.Entity<Prime>().Property(p => p.Montant).HasConversion(montant);
        modelBuilder.Entity<Retenue>().Property(r => r.Montant).HasConversion(montant);
        modelBuilder.Entity<Avance>().Property(a => a.Montant).HasConversion(montant);
    }
}
