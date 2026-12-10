using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Queries.MonBulletinDePaie;

/// <summary>PDF du bulletin de l'employé connecté, une fois la paie validée.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record MonBulletinDePaieQuery(int Annee, int Mois) : IQuery<Result<Fichier>>
{
    public const string Gabarit = "rh/bulletin-de-paie";
}
