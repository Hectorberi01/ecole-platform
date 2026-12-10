using BuildingBlocks.Persistence.Conventions;
using Evaluation.Domain.Notes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

/// <summary>Note d'un élève ; son historique va dans notes_historique, en ajout seul.</summary>
internal sealed class NoteEleveConfiguration : IEntityTypeConfiguration<NoteEleve>
{
    public void Configure(EntityTypeBuilder<NoteEleve> builder)
    {
        builder.ToTable("notes");
        builder.Property(n => n.Id).HasColumnName("eleve_id").ValueGeneratedNever();
        builder.HasKey("EvaluationId", nameof(NoteEleve.Id));
        builder.HasIndex(n => n.Id);
        var note = builder.ComplexProperty(n => n.Note);
        note.Property(x => x.Valeur).HasColumnName("note").HasPrecision(5, 2);
        note.Property(x => x.Bareme).EnValeur().HasColumnName("note_bareme");
        builder.OwnsMany(n => n.Traces, t =>
        {
            t.ToTable("notes_historique").AjoutSeul();
            t.WithOwner().HasForeignKey("EvaluationId", "EleveId");
            t.Property<long>("Id").UseIdentityAlwaysColumn();
            t.HasKey("Id");
            t.Property(x => x.Auteur).HasColumnName("auteur_id");
            t.Property(x => x.Ancienne).HasPrecision(5, 2);
            t.Property(x => x.Nouvelle).HasPrecision(5, 2);
        });
        builder.Navigation(n => n.Traces).HasField("_traces").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
