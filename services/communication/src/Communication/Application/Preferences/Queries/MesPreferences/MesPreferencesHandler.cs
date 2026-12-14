using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;

namespace Communication.Application.Preferences.Queries.MesPreferences;

internal sealed class MesPreferencesHandler(IPreferencesRepository preferences, IUtilisateurCourant courant) : IQueryHandler<MesPreferencesQuery, Result<MesPreferencesDto>>
{
    public async Task<Result<MesPreferencesDto>> Handle(MesPreferencesQuery request, CancellationToken cancellationToken)
    {
        var prefs = await preferences.DeAsync(courant.RequireId(), cancellationToken);
        return prefs is null
            ? new MesPreferencesDto(LangueDto.Francais, [])
            : new MesPreferencesDto(prefs.Langue.VersDto(), prefs.Desinscriptions.Select(d => new DesinscriptionDto(d.Canal.VersDto(), d.Evenement?.VersDto())).ToList());
    }
}
