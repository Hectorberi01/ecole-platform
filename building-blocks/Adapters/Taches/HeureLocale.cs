namespace BuildingBlocks.Adapters.Taches;

public static class HeureLocale
{
    public static readonly TimeZoneInfo Benin = TimeZoneInfo.FindSystemTimeZoneById("Africa/Porto-Novo");

    /// <summary>Jour calendaire au Bénin d'un instant de déclenchement.</summary>
    public static DateOnly JourAuBenin(this DateTimeOffset instant) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Benin).DateTime);
}
