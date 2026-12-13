using System.Data;
using Dapper;

namespace BuildingBlocks.Persistence.Lecture;

/// <summary>Colonne date (relue en DateTime par SqlClient) vers DateOnly.</summary>
internal sealed class DateOnlyHandler : SqlMapper.TypeHandler<DateOnly>
{
    public override void SetValue(IDbDataParameter parameter, DateOnly value)
    {
        parameter.DbType = DbType.Date;
        parameter.Value = value.ToDateTime(TimeOnly.MinValue);
    }

    public override DateOnly Parse(object value) => value switch
    {
        DateOnly date => date,
        DateTime dateHeure => DateOnly.FromDateTime(dateHeure),
        _ => DateOnly.FromDateTime(Convert.ToDateTime(value, System.Globalization.CultureInfo.InvariantCulture)),
    };
}
