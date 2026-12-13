using Ecole.Amorcage;

// dotnet run --project tools/Ecole.Amorcage -- [--gateway http://localhost:8080] [--env deploy/.env.prod] [--etat deploy/.amorcage-etat.json]
var options = OptionsAmorcage.Lire(args);
Console.WriteLine($"Amorçage « Les Lauriers » sur {options.Gateway}");
await new Amorcage(options).ExecuterAsync(CancellationToken.None);
Console.WriteLine("Amorçage terminé.");
