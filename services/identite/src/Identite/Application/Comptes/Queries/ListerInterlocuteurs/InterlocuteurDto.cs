namespace Identite.Application.Comptes.Queries.ListerInterlocuteurs;

/// <summary>Role : rôle principal (le plus haut dans l'ordre direction, secrétariat, surveillance, enseignement).</summary>
public sealed record InterlocuteurDto(Guid Id, string Nom, string Role);
