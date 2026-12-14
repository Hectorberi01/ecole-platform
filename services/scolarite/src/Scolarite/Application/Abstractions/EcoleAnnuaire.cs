namespace Scolarite.Application.Abstractions;

/// <summary>École de la plateforme : Groupe non nul pour un groupe scolaire (transfert sans délai entre ses écoles).</summary>
public sealed record EcoleAnnuaire(Guid Id, string Nom, Guid? Groupe);
