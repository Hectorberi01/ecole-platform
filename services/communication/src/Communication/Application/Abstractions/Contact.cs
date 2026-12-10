namespace Communication.Application.Abstractions;

public sealed record Contact(Guid Utilisateur, bool ALApplication, string? Telephone, string? Email);
