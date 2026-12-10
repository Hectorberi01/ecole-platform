using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Tests.Application.Fakes;

public sealed class TicketsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<TicketSupport, TicketSupportId>(u), ITicketSupportRepository;
