using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Encaissement;
using Finance.Domain.Facturation;

namespace Finance.Application.Encaissement.Commands.InitierPaiementMobileMoney;

internal sealed class InitierPaiementMobileMoneyHandler(
    IEcheancierRepository echeanciers,
    IPaiementRepository paiements,
    IPasserelleMobileMoney passerelle,
    IMoyenPaiementRepository moyens,
    ISessionCaisseRepository sessions,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<InitierPaiementMobileMoneyCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(InitierPaiementMobileMoneyCommand request, CancellationToken cancellationToken)
    {
        // Au guichet : caissier avec sa caisse ouverte (paiement rattaché à la session, hors espèces du tiroir).
        // Un compte à la fois caissier et parent (compte de test) paie comme parent tant que sa caisse est fermée.
        var session = courant.A(Roles.Caissier) ? await sessions.OuverteDuCaissierAsync(courant.RequireId(), cancellationToken) : null;
        var guichet = session is not null;
        if (!guichet && !courant.A(Roles.Parent))
        {
            return FinanceErrors.CaisseFermee;
        }

        var echeancier = await echeanciers.GetAsync(new EcheancierId(request.EcheancierId), cancellationToken);
        // Un parent ne paie que pour ses enfants (élèves du jeton) ; le caissier, pour tout élève de l'école.
        if (echeancier is null || (!guichet && courant.ElevesAccessibles is { } enfants && !enfants.Contains(echeancier.Eleve)))
        {
            return FinanceErrors.EcheancierIntrouvable;
        }

        var numero = NumeroMobileMoney.Depuis(request.NumeroPayeur);
        if (numero.IsFailure)
        {
            return numero.Error;
        }

        var ecole = new EcoleId(echeancier.TenantId);
        var operateur = request.Operateur.VersDomaine();
        var moyen = (await moyens.DeLEcoleAsync(cancellationToken)).SingleOrDefault(m => m.Operateur == operateur) ?? MoyenPaiement.ParDefaut(ecole, operateur);
        if (guichet ? !moyen.OuvertCaisse : !moyen.OuvertParents)
        {
            return EncaissementErrors.MoyenFerme;
        }

        var montant = Money.FromXof(request.Montant);
        var paiement = Paiement.InitierMobileMoney(ecole, echeancier.Eleve, echeancier.Id, montant, operateur, numero.Value, temps, moyen.FraisPayeur(montant), session?.Id);
        if (paiement.IsFailure)
        {
            return paiement.Error;
        }

        if (!await passerelle.DemanderPaiementAsync(paiement.Value.Id, operateur, numero.Value, paiement.Value.MontantDebite, cancellationToken))
        {
            return FinanceErrors.PasserelleIndisponible;
        }

        paiements.Add(paiement.Value);
        return paiement.Value.Id.Value;
    }
}
