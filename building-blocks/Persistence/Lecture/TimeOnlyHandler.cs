using System.Data;
using Dapper;

namespace BuildingBlocks.Persistence.Lecture;

/// <summary>Colonne time (relue en TimeSpan par SqlClient) vers TimeOnly.</summary>
internal sealed class TimeOnlyHandler : SqlMapper.TypeHandler<TimeOnly>
{
    public override void SetValue(IDbDataParameter parameter, TimeOnly value)
    {
        parameter.DbType = DbType.Time;
        parameter.Value = value.ToTimeSpan();
    }

    public override TimeOnly Parse(object value) => value switch
    {
        TimeOnly heure => heure,
        TimeSpan duree => TimeOnly.FromTimeSpan(duree),
        _ => TimeOnly.Parse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)!, System.Globalization.CultureInfo.InvariantCulture),
    };
}
