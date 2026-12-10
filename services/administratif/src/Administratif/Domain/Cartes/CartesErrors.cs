using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Cartes;

public static class CartesErrors
{
    public static readonly Error CarteRevoquee = Error.Conflict("carte.revoquee", "La carte est révoquée.");

    public static readonly Error PhotoManquante = Error.Validation("carte.photo-manquante", "Une carte d'élève porte une photo.");
}
