using Identite.Application.Echanges;

namespace Identite.Application.Ecoles.Queries.ParametresEcole;

/// <summary>Logo : clé de stockage (change à chaque nouveau logo) ; l'image se lit sur GET /logo-ecole.</summary>
public sealed record ParametresEcoleDto(string Nom, TypePeriodeDto TypePeriode, int Bareme, string Devise, string? Logo, string? Adresse = null, string? Telephone = null, string? Email = null);
