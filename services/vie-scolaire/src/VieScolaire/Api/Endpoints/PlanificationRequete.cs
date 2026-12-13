namespace VieScolaire.Api.Endpoints;

/// <summary>Lundi de la semaine à planifier (une autre date est ramenée à son lundi).</summary>
public sealed record PlanificationRequete(DateOnly Lundi);
