using System.Text.Json;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class DemandeTransfertConfiguration : IEntityTypeConfiguration<DemandeTransfert>
{
    public void Configure(EntityTypeBuilder<DemandeTransfert> builder)
    {
        builder.ToTable("demandes_transfert", ScolariteDbContext.SchemaGlobal, t => t.HasTrigger(ScolariteDbContext.TriggerJournal)).SansTenant();
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.MotifReport).EnValeur(500);
        builder.Property(d => d.MotifAnnulation).HasMaxLength(500);
        builder.Property(d => d.Dossier).HasConversion(new ConvertisseurDossier()).HasMaxLength(200);
        builder.Property(d => d.EtatCivilTransmis).HasConversion(new ConvertisseurEtatCivil()).HasColumnType("nvarchar(max)");
        builder.HasIndex(d => d.EcoleOrigine);
        builder.HasIndex(d => d.EcoleAccueil);
        builder.HasIndex(d => d.IdentiteEleve);
    }

    /// <summary>État civil transmis : copie JSON, relue par la fabrique du value object.</summary>
    private sealed class ConvertisseurEtatCivil() : ValueConverter<EtatCivil?, string?>(
        e => e == null ? null : JsonSerializer.Serialize(new EtatCivilJson(e.Nom, e.Prenoms, e.Sexe, e.DateNaissance, e.LieuNaissance), (JsonSerializerOptions?)null),
        v => v == null ? null : Relire(JsonSerializer.Deserialize<EtatCivilJson>(v, (JsonSerializerOptions?)null)!));

    private sealed record EtatCivilJson(string Nom, string Prenoms, Sexe Sexe, DateOnly DateNaissance, string? LieuNaissance);

    private static EtatCivil Relire(EtatCivilJson json) => EtatCivil.Creer(json.Nom, json.Prenoms, json.Sexe, json.DateNaissance, json.LieuNaissance).Value;

    /// <summary>Éléments du dossier en liste séparée par des virgules (EtatCivil,Tuteurs...).</summary>
    private sealed class ConvertisseurDossier() : ValueConverter<DossierTransfert?, string?>(
        d => d == null ? null : string.Join(',', d.Elements),
        v => v == null ? null : DossierTransfert.Composer(v.Split(',', StringSplitOptions.None).Select(Enum.Parse<ElementDossier>)).Value);
}
