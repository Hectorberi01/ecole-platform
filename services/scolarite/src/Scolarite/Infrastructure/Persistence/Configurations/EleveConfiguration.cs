using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Domain.Eleves;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class EleveConfiguration : IEntityTypeConfiguration<Eleve>
{
    public void Configure(EntityTypeBuilder<Eleve> builder)
    {
        builder.ToTable("eleves", ScolariteDbContext.SchemaEcole);
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Matricule).EnValeur(20);
        builder.HasIndex(e => new { e.TenantId, e.Matricule }).IsUnique();
        builder.HasIndex(e => e.IdentiteEleveId);
        builder.Property(e => e.Photo).EnValeur(PhotoRef.LongueurMaximale);
        builder.ComplexProperty(e => e.EtatCivil, ec =>
        {
            ec.Property(x => x.Nom).HasColumnName("nom").HasMaxLength(EtatCivil.LongueurMaximale);
            ec.Property(x => x.Prenoms).HasColumnName("prenoms").HasMaxLength(EtatCivil.LongueurMaximale);
            ec.Property(x => x.Sexe).HasColumnName("sexe");
            ec.Property(x => x.DateNaissance).HasColumnName("date_naissance");
            ec.Property(x => x.LieuNaissance).HasColumnName("lieu_naissance").HasMaxLength(EtatCivil.LongueurMaximale);
        });
        var reinscription = builder.ComplexProperty(e => e.Reinscription);
        reinscription.Property(x => x.Redouble).HasColumnName("reinscription_redouble");
        reinscription.Property(x => x.ProposeeLe).HasColumnName("reinscription_proposee_le");
        builder.OwnsMany(e => e.Pieces, p =>
        {
            p.ToTable("pieces_dossier", ScolariteDbContext.SchemaEcole);
            p.WithOwner().HasForeignKey("EleveId");
            p.HasKey(x => x.Id);
            p.Property(x => x.Id).ValueGeneratedNever();
            p.Property(x => x.Libelle).HasMaxLength(PieceDossier.LongueurMaximaleLibelle);
            p.Property(x => x.Fichier).HasMaxLength(PhotoRef.LongueurMaximale);
        });
        builder.Navigation(e => e.Pieces).HasField("_pieces").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.OwnsMany(e => e.Tuteurs, t =>
        {
            t.ToTable("liens_tuteurs", ScolariteDbContext.SchemaEcole);
            t.WithOwner().HasForeignKey("EleveId");
            t.Property(x => x.Id).HasColumnName("tuteur_id").ValueGeneratedNever();
            t.HasKey("EleveId", nameof(LienTuteur.Id));
            t.HasIndex(x => x.Id);
            t.Property(x => x.EstContactPrincipal).HasColumnName("contact_principal");
        });
        builder.Navigation(e => e.Tuteurs).HasField("_tuteurs").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
