using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Application.Notifications;
using Communication.Domain.Modeles;

namespace Communication.Application.Modeles.Queries.ListerModeles;

internal sealed class ListerModelesHandler(IModeleMessageRepository modeles) : IQueryHandler<ListerModelesQuery, Result<IReadOnlyList<ModeleDto>>>
{
    public async Task<Result<IReadOnlyList<ModeleDto>>> Handle(ListerModelesQuery request, CancellationToken cancellationToken)
    {
        var enregistres = (await modeles.DeLEcoleAsync(cancellationToken)).Select(m => (m.Evenement, m.Langue, m.Contenu.Texte)).ToList();
        var francais = Langue.Francais;
        var liste = Enum.GetValues<EvenementDeclencheur>()
            .Where(e => e != EvenementDeclencheur.CodeOtp)
            .SelectMany(e =>
            {
                var propres = enregistres.Where(m => m.Evenement == e).ToList();
                var parDefaut = propres.Any(m => m.Langue == francais)
                    ? []
                    : new[] { new ModeleDto(e.VersDto().ToString(), LangueDto.Francais.ToString(), ModelesParDefaut.Pour(e), Personnalise: false) };
                return parDefaut.Concat(propres.Select(m => new ModeleDto(e.VersDto().ToString(), m.Langue.VersDto().ToString(), m.Texte, Personnalise: true)));
            })
            .ToList();
        return liste;
    }
}
