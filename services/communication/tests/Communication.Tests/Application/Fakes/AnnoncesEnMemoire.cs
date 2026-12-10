using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Annonces;

namespace Communication.Tests.Application.Fakes;

public sealed class AnnoncesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Annonce, AnnonceId>(u), IAnnonceRepository;
