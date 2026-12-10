namespace Scolarite.Application.Eleves;

/// <summary>DoublonsPossibles : identifiants plateforme d'élèves au même nom, même date de naissance et même téléphone de tuteur.</summary>
public sealed record EleveCreeDto(Guid Id, string Matricule, string IdentifiantPlateforme, IReadOnlyList<string> DoublonsPossibles);
