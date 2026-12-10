using BuildingBlocks.Persistence.Conventions;
using Communication.Infrastructure.Persistence.Annuaire;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class ContactUtilisateurConfiguration : IEntityTypeConfiguration<ContactUtilisateur>
{
    public void Configure(EntityTypeBuilder<ContactUtilisateur> builder)
    {
        builder.ToTable("annuaire_utilisateurs").SansTenant();
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("utilisateur_id").ValueGeneratedNever();
        builder.Property(c => c.Telephone).HasMaxLength(20);
        builder.Property(c => c.Email).HasMaxLength(254);
    }
}
